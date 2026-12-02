using Microsoft.EntityFrameworkCore;
using Spottr.API.Data;
using Spottr.API.Models.Responses;
using Spottr.API.Models;

namespace Spottr.API.DataAccess.WorkoutDataAccess;

public interface IWorkoutReader
{
    Task<bool> UserExists(Guid userId);
    Task<List<WorkoutStatsResponse>> GetWorkoutStats(Guid userId, DateTime start, DateTime end);
    Task<List<Lift>> GetAllLifts();
    Task<bool> AreStrengthLifts(Guid[] liftIds);
    Task<List<PreviousLiftPerformanceResponse>> GetPreviousLiftPerformance(Guid userId);
}

public class WorkoutReader : IWorkoutReader
{
    private readonly AppDbContext _context;

    public WorkoutReader(AppDbContext context)
    {
        _context = context;
    }

    public Task<bool> UserExists(Guid userId)
    {
        return _context.Users.AnyAsync(user => user.Id == userId);
    }

    public async Task<List<WorkoutStatsResponse>> GetWorkoutStats(Guid userId, DateTime start, DateTime end)
    {
        var workouts = await _context.Workouts
            .Where(workout => workout.UserId == userId && workout.StartTime > start && workout.StartTime <= end)
            .OrderByDescending(workout => workout.StartTime)
            .ToListAsync();

        var workoutIds = workouts.Select(w => w.Id).ToList();

        var allSets = await _context.WorkoutSets
            .Include(ws => ws.Lift)
            .Where(ws => workoutIds.Contains(ws.WorkoutId))
            .OrderBy(ws => ws.SetNumber)
            .ToListAsync();

        var setsByWorkout = allSets.ToLookup(set => set.WorkoutId);
        return workouts.Select(workout =>
        {
            var sets = setsByWorkout[workout.Id];
            return new WorkoutStatsResponse
            {
                WorkoutId = workout.Id,
                StartTime = workout.StartTime,
                EndTime = workout.EndTime,
                DurationSeconds = workout.DurationSeconds,
                TotalVolume = workout.TotalVolume,
                ProofPhotoUrl = workout.ProofPhotoUrl,
                Status = workout.Status,
                CardioEntries = CardioEntryData.FromWorkoutSets(sets),
                Sets = sets.Where(set => !CardioEntryData.IsCardioSet(set))
                    .Select(set => new WorkoutSetSummary
                    {
                        LiftId = set.LiftId,
                        LiftName = set.Lift.LiftName,
                        MuscleGroup = set.Lift.MuscleGroup,
                        SetNumber = set.SetNumber,
                        Weight = set.Weight,
                        Reps = set.Reps
                    }).ToList()
            };
        }).ToList();
    }

    public Task<List<Lift>> GetAllLifts()
    {
        return _context.Lifts.ToListAsync();
    }
    
    public async Task<bool> AreStrengthLifts(Guid[] liftIds)
    {
        if (liftIds.Length == 0) return true;
        var count = await _context.Lifts.CountAsync(lift =>
            liftIds.Contains(lift.Id) && !EF.Functions.ILike(lift.LiftType.Trim(), CardioEntryData.LiftType));
        return count == liftIds.Length;
    }

    public async Task<List<PreviousLiftPerformanceResponse>> GetPreviousLiftPerformance(Guid userId)
    {
        var userSets = await _context.WorkoutSets
            .Include(ws => ws.Workout)
            .Include(ws => ws.Lift)
            .Where(ws => ws.Workout.UserId == userId &&
                !EF.Functions.ILike(ws.Lift.LiftType.Trim(), CardioEntryData.LiftType))
            .ToListAsync();

        return userSets
            .GroupBy(ws => ws.LiftId)
            .Select(liftGroup =>
            {
                // Find the most recent workout where this lift was performed
                var latestWorkout = liftGroup
                    .OrderByDescending(ws => ws.Workout.StartTime)
                    .First()
                    .Workout;

                var setsFromLatestSession = liftGroup
                    .Where(ws => ws.WorkoutId == latestWorkout.Id)
                    .OrderBy(ws => ws.SetNumber)
                    .Select(ws => new PreviousSetSummary
                    {
                        SetNumber = ws.SetNumber,
                        Weight = ws.Weight,
                        Reps = ws.Reps
                    })
                    .ToList();

                // Best set in that last session by estimated 1RM
                var topSet = setsFromLatestSession
                    .OrderByDescending(s => s.Weight * (1m + (s.Reps / 30m)))
                    .ThenByDescending(s => s.Weight)
                    .First();

                return new PreviousLiftPerformanceResponse
                {
                    LiftId = liftGroup.Key,
                    LiftName = liftGroup.First().Lift.LiftName,
                    LastPerformedAt = latestWorkout.StartTime,
                    BestWeight = topSet.Weight,
                    BestReps = topSet.Reps,
                    LastSets = setsFromLatestSession
                };
            })
            .ToList();
    }
}