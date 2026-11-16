namespace Spottr.API.Models.Responses;

public class WorkoutStatsResponse
{
    public Guid WorkoutId { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    public int DurationSeconds { get; set; }
    public decimal TotalVolume { get; set; }
    public string? ProofPhotoUrl { get; set; }
    public string Status { get; set; } = string.Empty;
}