namespace Spottr.API.Models.Responses;

public class GroupMemberResponse
{
    public Guid UserId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public DateTime JoinedAt { get; set; }
    public bool ActiveStatus { get; set; }
}