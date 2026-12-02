using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Query.Internal;
using Spottr.API.DataAccess.UserDataAccess;
using Spottr.API.Models;
using Spottr.API.Models.Requests.UserRequests;
using Spottr.API.Services;
using Spottr.API.Models.Responses;

namespace Spottr.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private readonly IUserService _userService;
    public UserController(IUserService userService)
    {
        _userService = userService;
    }

    // Http methods
    [HttpPost]
    [Route("CreateUser")]
    public async Task<IActionResult> CreateUser ([FromBody] User user)
    {
        try
        {
            bool isCreated = await _userService.CreateUser(user);
            if (!isCreated)
                return BadRequest("User Creation Failed");
            else 
                return Ok(new { userId = user.Id, user.Username });
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    [HttpPost]
    [Route("ConfirmUserLogin")]
    public async Task<IActionResult> ConfirmUserLogin([FromBody] LoginRequest request)
    {
        try
        {
           var user = await _userService.ConfirmUserLogin(request);
           if (user == null)
               return Unauthorized("Invalid username or password");
           
           return Ok(new { userId = user.Id, user.Username });
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }
    
    [HttpGet("GetUsersGroups/{userId:guid}")]
    public async Task<IActionResult> GetUsersGroups(Guid userId)
    {
        if (userId == Guid.Empty)
            return BadRequest("UserId is required.");

        var groups = await _userService.GetUsersGroups(userId);
        if (groups == null)
            return NotFound("User not found.");

        return Ok(groups);
    }
    
    [HttpGet("{userId:guid}/trophies")]
    public async Task<ActionResult<List<UserTrophyResponse>>> GetUserTrophies(Guid userId)
    {
        var trophies = await _userService.GetUserTrophies(userId);
        if (trophies == null)
            return NotFound();

        return Ok(trophies);
    }
}