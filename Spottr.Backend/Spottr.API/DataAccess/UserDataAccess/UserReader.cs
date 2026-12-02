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
    Task<List<UserTrophyResponse>> GetUserTrophies(Guid userId);
}

public class UserReader : IUserReader
{
    private readonly AppDbContext _context;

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

    public async Task<List<UserTrophyResponse>> GetUserTrophies(Guid userId)
    {
        await EvaluateCompletedGroupWinners();

        return await _context.TrophyCase
            .Include(t => t.Group)
            .Where(t => t.UserId == userId)
            .OrderByDescending(t => t.AwardedAt)
            .Select(t => new UserTrophyResponse
            {
                Id = t.Id,
                GroupId = t.GroupId,
                GroupName = t.Group.GroupName,
                TrophyName = t.TrophyName,
                BadgeIconUrl = t.BadgeIconUrl,
                AwardedAt = t.AwardedAt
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
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    private async Task EvaluateCompletedGroupWinners()
    {
        var now = DateTime.UtcNow;

        // Find ended groups that have not yet awarded a trophy
        var endedGroups = await _context.Groups
            .Where(g => g.EndTimestamp <= now && !_context.TrophyCase.Any(t => t.GroupId == g.GroupId))
            .ToListAsync();

        if (endedGroups.Count == 0) return;

        foreach (var group in endedGroups)
        {
            var standings = await _context.GroupWorkouts
                .Include(gw => gw.Workout)
                .Where(gw => gw.GroupId == group.GroupId)
                .GroupBy(gw => gw.Workout.UserId)
                .Select(g => new
                {
                    UserId = g.Key,
                    TotalPoints = g.Sum(x => x.PointsEarned),
                    TotalVolume = g.Sum(x => x.Workout.TotalVolume)
                })
                .OrderByDescending(x => x.TotalPoints)
                .ThenByDescending(x => x.TotalVolume)
                .ToListAsync();

            var winner = standings.FirstOrDefault();
            if (winner != null && winner.TotalPoints > 0)
            {
                var (trophyName, badgeIcon) = GetTrophyForPreference(group.ScoringPreference);

                _context.TrophyCase.Add(new TrophyCase
                {
                    Id = Guid.NewGuid(),
                    UserId = winner.UserId,
                    GroupId = group.GroupId,
                    TrophyName = trophyName,
                    BadgeIconUrl = badgeIcon,
                    AwardedAt = group.EndTimestamp
                });
            }

        }

        await _context.SaveChangesAsync();
    }

    private static (string trophyName, string icon) GetTrophyForPreference(string? scoringPreference)
    {
        var normalized = (scoringPreference ?? string.Empty)
            .Trim()
            .ToUpperInvariant()
            .Replace(" ", "_");

        return normalized switch
        {
            "TOTAL_WEIGHT" => ("Iron Champion", "mdi-weight-lifter"),
            "TIME_SPENT" => ("Grind Master", "mdi-timer-sand"),
            "PROGRESSIVE_OVERLOAD" => ("PR Titan", "mdi-trending-up"),
            _ => ("Group Champion", "mdi-trophy")
        };
    }
}