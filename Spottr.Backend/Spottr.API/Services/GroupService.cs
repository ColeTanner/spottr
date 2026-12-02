using Spottr.API.DataAccess.GroupDataAccess;
using Spottr.API.Models;
using Spottr.API.Models.Requests.GroupRequests;
using Spottr.API.Models.Responses;

namespace Spottr.API.Services;

public interface IGroupService
{
    Task<Groups?> CreateGroup(GroupRequest request);
    Task<(AddGroupMemberResult Result, Groups? Group)> AddGroupMember(AddGroupMemberRequest request);
    Task<List<GroupMemberResponse>?> GetAllMembers(Guid groupId);
    Task<GroupDataResponse?> GetAllGroupData(Guid groupId);
    Task<GroupDataResponse?> GetGroupByJoinCode(string joinCode);
    Task<DeleteGroupResult> DeleteGroup(Guid groupId, Guid authenticatedUserId);
    Task<List<GroupLeaderboardResponse>?> GetGroupLeaderboard(Guid groupId);
    Task<List<GroupWorkoutFeedResponse>?> GetRecentGroupWorkouts(Guid groupId);
}

public enum AddGroupMemberResult
{
    Added,
    GroupNotFound,
    UserNotFound,
    AlreadyMember
}

public enum DeleteGroupResult
{
    Deleted,
    GroupNotFound,
    NotCreator
}

public class GroupService : IGroupService
{
    private readonly IGroupReader _groupReader;
    private readonly IGroupWriter _groupWriter;

    public GroupService(IGroupReader groupReader, IGroupWriter groupWriter)
    {
        _groupReader = groupReader;
        _groupWriter = groupWriter;
    }

    public async Task<Groups?> CreateGroup(GroupRequest request)
    {
        if (!await _groupReader.CreatorExists(request.CreatedById))
            return null;

        var group = new Groups
        {
            GroupId = Guid.NewGuid(),
            GroupName = request.GroupName,
            DayLength = request.DayLength,
            StartTimestamp = request.StartTimestamp!.Value,
            EndTimestamp = request.EndTimestamp!.Value,
            JoinCode = request.JoinCode,
            ScoringPreference = request.ScoringPreference,
            CreatedById = request.CreatedById,
            GroupType = request.GroupType
        };

        await _groupWriter.CreateGroup(group);

        // Automatically enroll the creator as the Owner of the group
        await _groupWriter.AddMembership(new GroupMembership
        {
            GroupId = group.GroupId,
            UserId = request.CreatedById,
            Role = "Owner"
        });

        return group;
    }

    public async Task<(AddGroupMemberResult Result, Groups? Group)> AddGroupMember(AddGroupMemberRequest request)
    {
        Groups? group = null;
        if (request.GroupId.HasValue && request.GroupId.Value != Guid.Empty)
        {
            group = await _groupReader.GetGroupById(request.GroupId.Value);
        }
        else if (!string.IsNullOrWhiteSpace(request.JoinCode))
        {
            group = await _groupReader.GetGroupByJoinCode(request.JoinCode.Trim());
        }

        if (group == null)
            return (AddGroupMemberResult.GroupNotFound, null);

        if (!await _groupReader.CreatorExists(request.UserId))
            return (AddGroupMemberResult.UserNotFound, null);

        if (await _groupReader.MembershipExists(group.GroupId, request.UserId))
            return (AddGroupMemberResult.AlreadyMember, group);

        await _groupWriter.AddMembership(new GroupMembership
        {
            GroupId = group.GroupId,
            UserId = request.UserId,
            Role = "Member"
        });

        return (AddGroupMemberResult.Added, group);
    }

    public async Task<List<GroupMemberResponse>?> GetAllMembers(Guid groupId)
    {
        if (!await _groupReader.GroupExists(groupId))
            return null;

        return await _groupReader.GetAllMembers(groupId);
    }

    public Task<GroupDataResponse?> GetAllGroupData(Guid groupId)
    {
        return _groupReader.GetAllGroupData(groupId);
    }

    public Task<GroupDataResponse?> GetGroupByJoinCode(string joinCode)
    {
        return _groupReader.GetGroupDataByJoinCode(joinCode);
    }
    
    public async Task<DeleteGroupResult> DeleteGroup(Guid groupId, Guid authenticatedUserId)
    {
        if (await _groupWriter.DeleteGroupIfCreator(groupId, authenticatedUserId))
            return DeleteGroupResult.Deleted;

        return await _groupReader.GroupExists(groupId)
            ? DeleteGroupResult.NotCreator
            : DeleteGroupResult.GroupNotFound;
    }

    public Task<List<GroupLeaderboardResponse>?> GetGroupLeaderboard(Guid groupId)
    {
        return _groupReader.GetGroupLeaderboard(groupId);
    }
    
    public Task<List<GroupWorkoutFeedResponse>?> GetRecentGroupWorkouts(Guid groupId)
    {
        return _groupReader.GetRecentGroupWorkouts(groupId);
    }
    
}