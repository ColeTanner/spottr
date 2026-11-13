using Spottr.API.DataAccess.WorkoutDataAccess;
using Spottr.API.Models.Responses;

namespace Spottr.API.Services;

public interface IWorkoutService
{
    Task<List<WorkoutStatsResponse>?> GetWorkoutStats(Guid userId);
}

public class WorkoutService : IWorkoutService
{
    private readonly IWorkoutReader _workoutReader;
    private readonly IWorkoutWriter _workoutWriter;

    public WorkoutService(IWorkoutReader workoutReader, IWorkoutWriter workoutWriter)
    {
        _workoutReader = workoutReader;
        _workoutWriter = workoutWriter;
    }

    public async Task<List<WorkoutStatsResponse>?> GetWorkoutStats(Guid userId)
    {
        if (!await _workoutReader.UserExists(userId))
            return null;

        var now = DateTime.UtcNow;
        return await _workoutReader.GetWorkoutStats(userId, now.AddDays(-7), now);
    }
}