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
    Task<List<GroupLeaderboardResponse>?> GetGroupLeaderboard(Guid groupId);
    Task<List<GroupWorkoutFeedResponse>?> GetRecentGroupWorkouts(Guid groupId, int limit = 15);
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

    public async Task<List<GroupLeaderboardResponse>?> GetGroupLeaderboard(Guid groupId)
    {
        var group = await _context.Groups.FirstOrDefaultAsync(g => g.GroupId == groupId);
        if (group == null)
            return null;

        var members = await _context.GroupMemberships
            .Where(gm => gm.GroupId == groupId && gm.ActiveStatus)
            .Include(gm => gm.User)
            .ToListAsync();

        var groupEntries = await _context.GroupWorkouts
            .Where(gw => gw.GroupId == groupId)
            .Include(gw => gw.Workout)
            .ToListAsync();

        var results = members.Select(member =>
        {
            var userEntries = groupEntries
                .Where(gw => gw.Workout.UserId == member.UserId)
                .ToList();

            return new GroupLeaderboardResponse
            {
                UserId = member.UserId,
                Username = member.User.Username,
                WorkoutsCount = userEntries.Count,
                TotalVolume = userEntries.Sum(gw => gw.Workout.TotalVolume),
                TotalMinutes = userEntries.Sum(gw => gw.Workout.DurationSeconds) / 60,
                PrCount = userEntries.Sum(gw => gw.PrCount),
                Points = userEntries.Sum(gw => gw.PointsEarned)
            };
        })
        .OrderByDescending(r => r.Points)
        .ThenByDescending(r => r.WorkoutsCount)
        .ThenBy(r => r.Username)
        .ToList();

        for (int i = 0; i < results.Count; i++)
        {
            results[i].Rank = i + 1;
        }

        // Automatically crown the #1 ranked member once the group's EndTimestamp has passed
        if (group.EndTimestamp <= DateTime.UtcNow && results.Count > 0 && results[0].Points > 0)
        {
            var alreadyAwarded = await _context.TrophyCase.AnyAsync(t => t.GroupId == groupId);
            if (!alreadyAwarded)
            {
                var winner = results[0];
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

                await _context.SaveChangesAsync();
            }
        }

        return results;
    }

    public async Task<List<GroupWorkoutFeedResponse>?> GetRecentGroupWorkouts(Guid groupId, int limit = 15)
    {
        var groupExists = await _context.Groups.AnyAsync(g => g.GroupId == groupId);
        if (!groupExists)
            return null;

        var recentShared = await _context.GroupWorkouts
            .Where(gw => gw.GroupId == groupId)
            .Include(gw => gw.Workout)
                .ThenInclude(w => w.User)
            .OrderByDescending(gw => gw.SharedAt)
            .Take(limit)
            .ToListAsync();

        var workoutIds = recentShared.Select(gw => gw.WorkoutId).ToList();

        var sets = await _context.WorkoutSets
            .Where(ws => workoutIds.Contains(ws.WorkoutId))
            .Include(ws => ws.Lift)
            .ToListAsync();

        var setsByWorkout = sets.ToLookup(set => set.WorkoutId);
        return recentShared.Select(gw =>
        {
            var workout = gw.Workout;
            var workoutSets = setsByWorkout[gw.WorkoutId];
            var strengthSets = workoutSets
                .Where(set => !CardioEntryData.IsCardioSet(set))
                .OrderBy(s => s.Timestamp)
                .ThenBy(s => s.SetNumber)
                .ToList();

            var exerciseSummaries = strengthSets
                .GroupBy(s => s.Lift.LiftName)
                .Select(g =>
                {
                    var bestSet = g
                        .OrderByDescending(s => s.Weight)
                        .ThenByDescending(s => s.Reps)
                        .First();

                    return new GroupWorkoutLiftSummary
                    {
                        LiftName = g.Key,
                        SetsCount = g.Count(),
                        TopWeight = bestSet.Weight,
                        TopReps = bestSet.Reps
                    };
                })
                .ToList();

            return new GroupWorkoutFeedResponse
            {
                WorkoutId = gw.WorkoutId,
                UserId = workout.UserId,
                Username = workout.User.Username,
                StartTime = workout.StartTime,
                SharedAt = gw.SharedAt,
                DurationSeconds = workout.DurationSeconds,
                TotalVolume = workout.TotalVolume,
                TotalSets = strengthSets.Count,
                Points = gw.PointsEarned,
                CardioEntries = CardioEntryData.FromWorkoutSets(workoutSets),
                Exercises = exerciseSummaries
            };
        }).ToList();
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