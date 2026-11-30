namespace Spottr.API.Models.Responses;

public class GroupLeaderboardResponse
{
    public int Rank { get; set; }
    public Guid UserId { get; set; }
    public string Username { get; set; } = string.Empty;
    public int WorkoutsCount { get; set; }
    public decimal TotalVolume { get; set; }
    public int TotalMinutes { get; set; }
    public int PrCount { get; set; }
    public int Points { get; set; }
}