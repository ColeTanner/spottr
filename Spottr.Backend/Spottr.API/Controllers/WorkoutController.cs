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

        if (request.Sets == null || request.Sets.Count == 0)
            return BadRequest("At least one strength set is required.");

        var result = await _workoutService.SaveWorkout(request);
        if (result == null)
            return NotFound("User not found.");

        return Ok(result);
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