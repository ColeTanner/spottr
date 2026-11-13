using Microsoft.EntityFrameworkCore;
using Spottr.API.Data;
using Spottr.API.Models;
using Spottr.API.Models.Responses;

namespace Spottr.API.DataAccess.GroupDataAccess;

public interface IGroupReader
{
    Task<bool> CreatorExists(Guid userId);
    Task<bool> GroupExists(Guid groupId);
    Task<Groups?> GetGroupByJoinCode(string joinCode);
    Task<Groups?> GetGroupById(Guid groupId);
    Task<bool> MembershipExists(Guid groupId, Guid userId);
    Task<List<GroupMemberResponse>> GetAllMembers(Guid groupId);
    Task<GroupDataResponse?> GetAllGroupData(Guid groupId);
    Task<GroupDataResponse?> GetGroupDataByJoinCode(string joinCode);
}

public class GroupReader : IGroupReader
{
    private readonly AppDbContext _context;

    public GroupReader(AppDbContext context)
    {
        _context = context;
    }

    public Task<bool> CreatorExists(Guid userId)
    {
        return _context.Users.AnyAsync(user => user.Id == userId);
    }

    public Task<bool> GroupExists(Guid groupId)
    {
        return _context.Groups.AnyAsync(group => group.GroupId == groupId);
    }

    public Task<Groups?> GetGroupByJoinCode(string joinCode)
    {
        var normalizedCode = joinCode.Trim().ToUpper();
        return _context.Groups
            .FirstOrDefaultAsync(group => group.JoinCode.ToUpper() == normalizedCode);
    }

    public Task<Groups?> GetGroupById(Guid groupId)
    {
        return _context.Groups
            .FirstOrDefaultAsync(group => group.GroupId == groupId);
    }

    public Task<bool> MembershipExists(Guid groupId, Guid userId)
    {
        return _context.GroupMemberships.AnyAsync(membership => membership.GroupId == groupId && membership.UserId == userId);
    }

    public Task<List<GroupMemberResponse>> GetAllMembers(Guid groupId)
    {
        return _context.GroupMemberships
            .Where(membership => membership.GroupId == groupId)
            .Select(membership => new GroupMemberResponse
            {
                UserId = membership.UserId,
                Username = membership.User.Username,
                Role = membership.Role,
                JoinedAt = membership.JoinedAt,
                ActiveStatus = membership.ActiveStatus
            })
            .ToListAsync();
    }

    public Task<GroupDataResponse?> GetAllGroupData(Guid groupId)
    {
        return _context.Groups
            .Where(group => group.GroupId == groupId)
            .Select(group => new GroupDataResponse
            {
                GroupId = group.GroupId,
                GroupName = group.GroupName,
                DayLength = group.DayLength,
                StartTimestamp = group.StartTimestamp,
                EndTimestamp = group.EndTimestamp,
                JoinCode = group.JoinCode,
                ScoringPreference = group.ScoringPreference,
                CreatedById = group.CreatedById,
                GroupType = group.GroupType
            })
            .FirstOrDefaultAsync();
    }

    public Task<GroupDataResponse?> GetGroupDataByJoinCode(string joinCode)
    {
        var normalizedCode = joinCode.Trim().ToUpper();
        return _context.Groups
            .Where(group => group.JoinCode.ToUpper() == normalizedCode)
            .Select(group => new GroupDataResponse
            {
                GroupId = group.GroupId,
                GroupName = group.GroupName,
                DayLength = group.DayLength,
                StartTimestamp = group.StartTimestamp,
                EndTimestamp = group.EndTimestamp,
                JoinCode = group.JoinCode,
                ScoringPreference = group.ScoringPreference,
                CreatedById = group.CreatedById,
                GroupType = group.GroupType
            })
            .FirstOrDefaultAsync();
    }
}