namespace Spottr.API.Models.Requests.GroupRequests;

public class AddGroupMemberRequest
{
    public Guid? GroupId { get; set; }
    public string? JoinCode { get; set; }
    public Guid UserId { get; set; }
}