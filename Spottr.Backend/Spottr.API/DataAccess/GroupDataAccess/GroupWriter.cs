using Microsoft.EntityFrameworkCore;
using Spottr.API.Data;
using Spottr.API.Models;

namespace Spottr.API.DataAccess.GroupDataAccess;

public interface IGroupWriter
{
    Task CreateGroup(Groups group);
    Task AddMembership(GroupMembership membership);
    Task<bool> DeleteGroupIfCreator(Guid groupId, Guid authenticatedUserId);
}

public class GroupWriter : IGroupWriter
{
    private readonly AppDbContext _context;

    public GroupWriter(AppDbContext context)
    {
        _context = context;
    }

    public async Task CreateGroup(Groups group)
    {
        _context.Groups.Add(group);
        await _context.SaveChangesAsync();
    }

    public async Task AddMembership(GroupMembership membership)
    {
        _context.GroupMemberships.Add(membership);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> DeleteGroupIfCreator(Guid groupId, Guid authenticatedUserId)
    {
        var deleted = await _context.Groups
            .Where(group => group.GroupId == groupId && group.CreatedById == authenticatedUserId)
            .ExecuteDeleteAsync();

        return deleted == 1;
    }
}
