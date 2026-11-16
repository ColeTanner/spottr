using Microsoft.AspNetCore.Mvc;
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
    public async Task<IActionResult> GetWorkoutStats(Guid userId)
    {
        if (userId == Guid.Empty)
            return BadRequest("UserId is required.");

        var workouts = await _workoutService.GetWorkoutStats(userId);
        if (workouts == null)
            return NotFound("User not found.");

        return Ok(workouts);
    }
}