using Microsoft.AspNetCore.Mvc;
using Spottr.API.Models.Requests.WorkoutRequests;
using Spottr.API.Services;

namespace Spottr.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class WorkoutController : ControllerBase
{
    private readonly IWorkoutService _workoutService;

    public WorkoutController(IWorkoutService workoutService)
    {
        _workoutService = workoutService;
    }

    [HttpGet("GetWorkoutStats/{userId:guid}")]
    public async Task<IActionResult> GetWorkoutStats(Guid userId, [FromQuery] int days = 7)
    {
        if (userId == Guid.Empty)
            return BadRequest("UserId is required.");

        var workouts = await _workoutService.GetWorkoutStats(userId, days);
        if (workouts == null)
            return NotFound("User not found.");

        return Ok(workouts);
    }

    [HttpGet("GetAllLifts")]
    public async Task<IActionResult> GetAllLifts()
    {
        var lifts = await _workoutService.GetAllLifts();
        return Ok(lifts);
    }

    [HttpPost("SaveWorkout")]
    public async Task<IActionResult> SaveWorkout([FromBody] SaveWorkoutRequest request)
    {
        if (request.UserId == Guid.Empty)
            return BadRequest("UserId is required.");

        if (request.Sets.Count == 0 && request.CardioEntries.Count == 0)
            return BadRequest("Add at least one strength set or cardio entry.");

        if (request.Sets.Any(set => set is null || set.Weight < 0 || set.Reps <= 0))
            return BadRequest("Strength sets need a nonnegative weight and at least one rep.");

        if (request.CardioEntries.Any(entry =>
                entry is null || entry.DurationSeconds <= 0 || entry.DistanceMiles is <= 0))
            return BadRequest("Cardio time and any distance entered must be positive.");

        if (request.CardioEntries.Count > 0)
        {
            var seconds = request.GetRecordedDurationSeconds();
            if (seconds > int.MaxValue || seconds > request.EndTime.Ticks / TimeSpan.TicksPerSecond)
                return BadRequest("The recorded duration must fit within the workout's end time.");
        }

        var (result, workout) = await _workoutService.SaveWorkout(request);
        return result switch
        {
            SaveWorkoutResult.Saved => Ok(workout),
            SaveWorkoutResult.UserNotFound => NotFound("User not found."),
            SaveWorkoutResult.InvalidStrengthLift => BadRequest("Choose a strength exercise from the catalog. Log cardio using Add cardio."),
            SaveWorkoutResult.VolumeOutOfRange => BadRequest("The total lifting volume is too large."),
            _ => throw new InvalidOperationException("Unexpected workout save result.")
        };
    }
    
    [HttpGet("GetPreviousLiftPerformance/{userId:guid}")]
    public async Task<IActionResult> GetPreviousLiftPerformance(Guid userId)
    {
        if (userId == Guid.Empty)
            return BadRequest("UserId is required.");

        var history = await _workoutService.GetPreviousLiftPerformance(userId);
        if (history == null)
            return NotFound("User not found.");

        return Ok(history);
    }
}