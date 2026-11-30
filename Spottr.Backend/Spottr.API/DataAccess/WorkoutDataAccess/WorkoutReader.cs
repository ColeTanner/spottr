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

        var setsByWorkout = await _context.WorkoutSets
            .Include(ws => ws.Lift)
            .Where(ws => workoutIds.Contains(ws.WorkoutId))
            .OrderBy(ws => ws.SetNumber)
            .ToListAsync();

        var setsLookup = setsByWorkout
            .GroupBy(ws => ws.WorkoutId)
            .ToDictionary(
                g => g.Key,
                g => g.Select(ws => new WorkoutSetSummary
                {
                    LiftId = ws.LiftId,
                    LiftName = ws.Lift.LiftName,
                    MuscleGroup = ws.Lift.MuscleGroup,
                    SetNumber = ws.SetNumber,
                    Weight = ws.Weight,
                    Reps = ws.Reps
                }).ToList()
            );

        return workouts.Select(workout => new WorkoutStatsResponse
        {
            WorkoutId = workout.Id,
            StartTime = workout.StartTime,
            EndTime = workout.EndTime,
            DurationSeconds = workout.DurationSeconds,
            TotalVolume = workout.TotalVolume,
            ProofPhotoUrl = workout.ProofPhotoUrl,
            Status = workout.Status,
            Sets = setsLookup.TryGetValue(workout.Id, out var sets) ? sets : new List<WorkoutSetSummary>()
        }).ToList();
    }

    public Task<List<Lift>> GetAllLifts()
    {
        return _context.Lifts.ToListAsync();
    }
    
    public async Task<List<PreviousLiftPerformanceResponse>> GetPreviousLiftPerformance(Guid userId)
    {
        var userSets = await _context.WorkoutSets
            .Include(ws => ws.Workout)
            .Include(ws => ws.Lift)
            .Where(ws => ws.Workout.UserId == userId)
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