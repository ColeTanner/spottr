using Microsoft.AspNetCore.Mvc;
using Spottr.API.Models.Requests.GroupRequests;
using Spottr.API.Models.Requests.UserRequests;
using Spottr.API.Services;

namespace Spottr.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GroupController : ControllerBase
{
    private readonly IGroupService _groupService;
    private readonly IUserService _userService;

    public GroupController(IGroupService groupService, IUserService userService)
    {
        _groupService = groupService;
        _userService = userService;
    }

    [HttpPost("CreateGroup")]
    public async Task<IActionResult> CreateGroup([FromBody] GroupRequest request)
    {
        var group = await _groupService.CreateGroup(request);
        if (group == null)
            return BadRequest("Creator not found");

        return StatusCode(StatusCodes.Status201Created, group);
    }

    [HttpDelete("DeleteGroup/{groupId:guid}")]
    public async Task<IActionResult> DeleteGroup(Guid groupId, [FromBody] LoginRequest credentials)
    {
        if (groupId == Guid.Empty)
            return BadRequest("GroupId is required.");

        var user = await _userService.ConfirmUserLogin(credentials);
        if (user == null)
            return Unauthorized("Your password could not be verified.");

        var result = await _groupService.DeleteGroup(groupId, user.Id);
        return result switch
        {
            DeleteGroupResult.Deleted => NoContent(),
            DeleteGroupResult.NotCreator => StatusCode(StatusCodes.Status403Forbidden,
                "Only the group creator can delete this group."),
            _ => NotFound("Group not found.")
        };
    }

    [HttpPost("AddUser")]
    public async Task<IActionResult> AddUser([FromBody] AddGroupMemberRequest request)
    {
        if ((!request.GroupId.HasValue || request.GroupId == Guid.Empty) && string.IsNullOrWhiteSpace(request.JoinCode))
            return BadRequest("GroupId or JoinCode is required.");

        if (request.UserId == Guid.Empty)
            return BadRequest("UserId is required.");

        var (result, group) = await _groupService.AddGroupMember(request);
        return result switch
        {
            AddGroupMemberResult.GroupNotFound => NotFound("Group not found with the provided code or ID."),
            AddGroupMemberResult.UserNotFound => NotFound("User not found."),
            AddGroupMemberResult.AlreadyMember => Conflict(new { message = "You are already a member of this group.", groupId = group?.GroupId, groupName = group?.GroupName }),
            _ => StatusCode(StatusCodes.Status201Created, new { message = "Successfully joined group.", groupId = group?.GroupId, groupName = group?.GroupName })
        };
    }

    [HttpGet("GetGroupByJoinCode/{joinCode}")]
    public async Task<IActionResult> GetGroupByJoinCode(string joinCode)
    {
        if (string.IsNullOrWhiteSpace(joinCode))
            return BadRequest("JoinCode is required.");

        var group = await _groupService.GetGroupByJoinCode(joinCode);
        if (group == null)
            return NotFound("Group not found.");

        return Ok(group);
    }

    [HttpGet("GetAllMembers/{groupId:guid}")]
    public async Task<IActionResult> GetAllMembers(Guid groupId)
    {
        if (groupId == Guid.Empty)
            return BadRequest("GroupId is required.");

        var members = await _groupService.GetAllMembers(groupId);
        if (members == null)
            return NotFound("Group not found.");

        return Ok(members);
    }

    [HttpGet("GetAllGroupData/{groupId:guid}")]
    public async Task<IActionResult> GetAllGroupData(Guid groupId)
    {
        if (groupId == Guid.Empty)
            return BadRequest("GroupId is required.");

        var group = await _groupService.GetAllGroupData(groupId);
        if (group == null)
            return NotFound("Group not found.");

        return Ok(group);
    }
    
    [HttpGet("GetLeaderboard/{groupId:guid}")]
    public async Task<IActionResult> GetLeaderboard(Guid groupId)
    {
        if (groupId == Guid.Empty)
            return BadRequest("GroupId is required.");

        var leaderboard = await _groupService.GetGroupLeaderboard(groupId);
        if (leaderboard == null)
            return NotFound("Group not found.");

        return Ok(leaderboard);
    }
    
    [HttpGet("GetRecentWorkouts/{groupId:guid}")]
    public async Task<IActionResult> GetRecentWorkouts(Guid groupId)
    {
        if (groupId == Guid.Empty)
            return BadRequest("GroupId is required.");

        var workouts = await _groupService.GetRecentGroupWorkouts(groupId);
        if (workouts == null)
            return NotFound("Group not found.");

        return Ok(workouts);
    }
}