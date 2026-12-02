using Microsoft.EntityFrameworkCore;
using Spottr.API.Data;
using Spottr.API.Models;
using Spottr.API.Models.Requests.WorkoutRequests;
using Spottr.API.Models.Responses;

namespace Spottr.API.DataAccess.WorkoutDataAccess;

public interface IWorkoutWriter
{
    Task<SaveWorkoutResponse> SaveWorkout(SaveWorkoutRequest request);
}

public class WorkoutWriter : IWorkoutWriter
{
    private readonly AppDbContext _context;

    public WorkoutWriter(AppDbContext context)
    {
        _context = context;
    }

    public async Task<SaveWorkoutResponse> SaveWorkout(SaveWorkoutRequest request)
    {
        var workout = new Workout
        {
            Id = Guid.NewGuid(),
            UserId = request.UserId,
            StartTime = request.StartTime,
            EndTime = request.EndTime,
            DurationSeconds = request.DurationSeconds,
            TotalVolume = request.TotalVolume,
            Status = "Completed"
        };

        _context.Workouts.Add(workout);

        var workoutSets = request.Sets.Select(s => new WorkoutSet
        {
            Id = Guid.NewGuid(),
            WorkoutId = workout.Id,
            LiftId = s.LiftId,
            SetNumber = s.SetNumber,
            Weight = s.Weight,
            Reps = s.Reps,
            Timestamp = DateTime.UtcNow
        }).ToList();

        if (workoutSets.Count > 0)
        {
            _context.WorkoutSets.AddRange(workoutSets);
        }

        var distinctGroupIds = request.GroupIds.Distinct().ToList();
        var groupWorkouts = new List<GroupWorkout>();
        var groupPointsSummaries = new List<GroupWorkoutPointsSummary>();

        if (distinctGroupIds.Count > 0)
        {
            var targetGroups = await _context.Groups
                .Where(g => distinctGroupIds.Contains(g.GroupId))
                .ToListAsync();

            var liftIdsInWorkout = workoutSets.Select(s => s.LiftId).Distinct().ToList();

            // Fetch prior sets for these lifts before this workout to detect PRs
            var priorUserSets = await _context.WorkoutSets
                .Include(ws => ws.Workout)
                .Where(ws =>
                    ws.Workout.UserId == request.UserId &&
                    liftIdsInWorkout.Contains(ws.LiftId) &&
                    ws.Workout.StartTime < workout.StartTime)
                .ToListAsync();

            // Base scores: diminishing returns on volume + 120-minute cap on duration
            double volumePts = workout.TotalVolume > 0
                ? Math.Pow((double)workout.TotalVolume, 0.72) / 10.0
                : 0;
            double timePts = Math.Min(120.0, workout.DurationSeconds / 60.0) * 1.5;
            double overloadPts = 0;
            int prCount = 0;
            int newLiftCount = 0;

            foreach (var liftGroup in workoutSets.GroupBy(s => s.LiftId))
            {
                var liftId = liftGroup.Key;
                double currentBestE1Rm = liftGroup.Max(s => CalculateE1Rm(s.Weight, s.Reps));

                var priorSetsForLift = priorUserSets
                    .Where(s => s.LiftId == liftId)
                    .ToList();

                if (priorSetsForLift.Count == 0)
                {
                    if (newLiftCount < 2)
                    {
                        overloadPts += 25.0;
                        newLiftCount++;
                    }
                }
                else
                {
                    double priorBestE1Rm = priorSetsForLift.Max(s => CalculateE1Rm(s.Weight, s.Reps));
                    if (currentBestE1Rm > priorBestE1Rm)
                    {
                        prCount++;
                        double pctGain = priorBestE1Rm > 0
                            ? Math.Min(0.25, (currentBestE1Rm - priorBestE1Rm) / priorBestE1Rm)
                            : 0;
                        overloadPts += 50.0 + (pctGain * 100.0);
                    }
                    else if (currentBestE1Rm >= priorBestE1Rm * 0.98)
                    {
                        overloadPts += 20.0;
                    }
                }
            }

            foreach (var group in targetGroups)
            {
                var (wVol, wTime, wProg) = GetScoringWeights(group.ScoringPreference);
                int earnedPoints = (int)Math.Round(
                    (volumePts * wVol) +
                    (timePts * wTime) +
                    (overloadPts * wProg)
                );

                groupWorkouts.Add(new GroupWorkout
                {
                    Id = Guid.NewGuid(),
                    GroupId = group.GroupId,
                    WorkoutId = workout.Id,
                    PointsEarned = earnedPoints,
                    PrCount = prCount,
                    SharedAt = DateTime.UtcNow
                });

                groupPointsSummaries.Add(new GroupWorkoutPointsSummary
                {
                    GroupId = group.GroupId,
                    GroupName = group.GroupName,
                    PointsEarned = earnedPoints,
                    PrCount = prCount
                });
            }

            if (groupWorkouts.Count > 0)
            {
                _context.GroupWorkouts.AddRange(groupWorkouts);
            }
        }

        await _context.SaveChangesAsync();

        return new SaveWorkoutResponse
        {
            WorkoutId = workout.Id,
            SetsSaved = workoutSets.Count,
            GroupsShared = groupWorkouts.Count,
            GroupPoints = groupPointsSummaries
        };
    }

    private static double CalculateE1Rm(decimal weight, int reps)
    {
        if (weight <= 0 || reps <= 0) return 0;
        return (double)weight * (1.0 + (reps / 30.0));
    }

    private static (double vol, double time, double prog) GetScoringWeights(string? preference)
    {
        var normalized = (preference ?? string.Empty)
            .Trim()
            .ToUpperInvariant()
            .Replace(" ", "_");

        return normalized switch
        {
            "TOTAL_WEIGHT" => (0.60, 0.20, 0.20),
            "TIME_SPENT" => (0.20, 0.60, 0.20),
            "PROGRESSIVE_OVERLOAD" => (0.20, 0.20, 0.60),
            _ => (0.34, 0.33, 0.33)
        };
    }
}