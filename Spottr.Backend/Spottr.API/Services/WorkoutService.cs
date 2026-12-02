using Spottr.API.DataAccess.WorkoutDataAccess;
using Spottr.API.Models.Requests.WorkoutRequests;
using Spottr.API.Models.Responses;
using Spottr.API.Models;

namespace Spottr.API.Services;

public interface IWorkoutService
{
    Task<List<WorkoutStatsResponse>?> GetWorkoutStats(Guid userId, int days = 7);
    Task<List<Lift>> GetAllLifts();
    Task<SaveWorkoutResponse?> SaveWorkout(SaveWorkoutRequest request);
    Task<List<PreviousLiftPerformanceResponse>?> GetPreviousLiftPerformance(Guid userId);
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

    public async Task<List<WorkoutStatsResponse>?> GetWorkoutStats(Guid userId, int days = 7)
    {
        if (!await _workoutReader.UserExists(userId))
            return null;

        var safeDays = days > 0 ? days : 7;
        var now = DateTime.UtcNow;
        return await _workoutReader.GetWorkoutStats(userId, now.AddDays(-safeDays), now);
    }

    public async Task<List<Lift>> GetAllLifts()
    {
        return await _workoutReader.GetAllLifts();
    }

    public async Task<SaveWorkoutResponse?> SaveWorkout(SaveWorkoutRequest request)
    {
        if (!await _workoutReader.UserExists(request.UserId))
            return null;

        return await _workoutWriter.SaveWorkout(request);
    }

    public async Task<List<PreviousLiftPerformanceResponse>?> GetPreviousLiftPerformance(Guid userId)
    {
        if (!await _workoutReader.UserExists(userId))
            return null;

        return await _workoutReader.GetPreviousLiftPerformance(userId);
    }
}