using Microsoft.EntityFrameworkCore;
using Spottr.API.Data;
using Spottr.API.Models.Responses;

namespace Spottr.API.DataAccess.WorkoutDataAccess;

public interface IWorkoutReader
{
    Task<bool> UserExists(Guid userId);
    Task<List<WorkoutStatsResponse>> GetWorkoutStats(Guid userId, DateTime start, DateTime end);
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

    public Task<List<WorkoutStatsResponse>> GetWorkoutStats(Guid userId, DateTime start, DateTime end)
    {
        return _context.Workouts
            .Where(workout => workout.UserId == userId && workout.StartTime > start && workout.StartTime <= end)
            .OrderByDescending(workout => workout.StartTime)
            .Select(workout => new WorkoutStatsResponse
            {
                WorkoutId = workout.Id,
                StartTime = workout.StartTime,
                EndTime = workout.EndTime,
                DurationSeconds = workout.DurationSeconds,
                TotalVolume = workout.TotalVolume,
                ProofPhotoUrl = workout.ProofPhotoUrl,
                Status = workout.Status
            })
            .ToListAsync();
    }
}