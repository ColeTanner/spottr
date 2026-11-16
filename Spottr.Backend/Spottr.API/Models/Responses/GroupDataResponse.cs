namespace Spottr.API.Models.Responses;

public class GroupDataResponse
{
    public Guid GroupId { get; set; }
    public string GroupName { get; set; } = string.Empty;
    public string DayLength { get; set; } = string.Empty;
    public DateTime StartTimestamp { get; set; }
    public DateTime EndTimestamp { get; set; }
    public string JoinCode { get; set; } = string.Empty;
    public string ScoringPreference { get; set; } = string.Empty;
    public Guid CreatedById { get; set; }
    public string GroupType { get; set; } = string.Empty;
}