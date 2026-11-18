namespace Spottr.API.DataAccess.UserDataAccess;
using Microsoft.EntityFrameworkCore;
using Spottr.API.Data;
using Spottr.API.Models;
using Spottr.API.Models.Responses;

public interface IUserReader
{
    Task<User?> GetUserByUsername(string username);
    Task<bool> UserExists(Guid userId);
    Task<List<UserGroupResponse>> GetUsersGroups(Guid userId);
}
public class UserReader : IUserReader
{
    AppDbContext _context;
    public UserReader(AppDbContext context)
    {
        _context = context;
    }

    public Task<bool> UserExists(Guid userId)
    {
        return _context.Users.AnyAsync(user => user.Id == userId);
    }

    public Task<List<UserGroupResponse>> GetUsersGroups(Guid userId)
    {
        return _context.GroupMemberships
            .Where(membership => membership.UserId == userId)
            .Select(membership => new UserGroupResponse
            {
                GroupId = membership.GroupId,
                GroupName = membership.Group.GroupName,
                DayLength = membership.Group.DayLength,
                StartTimestamp = membership.Group.StartTimestamp,
                EndTimestamp = membership.Group.EndTimestamp,
                ScoringPreference = membership.Group.ScoringPreference,
                GroupType = membership.Group.GroupType,
                CreatedById = membership.Group.CreatedById,
                Role = membership.Role,
                JoinedAt = membership.JoinedAt,
                ActiveStatus = membership.ActiveStatus
            })
            .ToListAsync();
    }

    public Task<User?> GetUserByUsername(string username)
    {
        try
        {
            var userFromDb = _context.Users.FirstOrDefault(u => u.Username == username);
            if (userFromDb == null)
            {
                return Task.FromResult<User?>(null);
            }
            return Task.FromResult<User?>(userFromDb);
        }
        catch(Exception e)
        {
            Console.WriteLine(e);
            throw;
        }

    }
}