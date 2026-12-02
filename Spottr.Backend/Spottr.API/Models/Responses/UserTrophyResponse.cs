namespace Spottr.API.Models.Responses;

public class UserTrophyResponse
{
    public Guid Id { get; set; }
    public Guid GroupId { get; set; }
    public string GroupName { get; set; } = string.Empty;
    public string TrophyName { get; set; } = string.Empty;
    public string? BadgeIconUrl { get; set; }
    public DateTime AwardedAt { get; set; }
}