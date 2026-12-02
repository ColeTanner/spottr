namespace Spottr.API.Models.Responses;

public class GroupWorkoutFeedResponse
{
    public Guid WorkoutId { get; set; }
    public Guid UserId { get; set; }
    public string Username { get; set; } = string.Empty;
    public DateTime StartTime { get; set; }
    public DateTime SharedAt { get; set; }
    public int DurationSeconds { get; set; }
    public decimal TotalVolume { get; set; }
    public int TotalSets { get; set; }
    public int Points { get; set; }
    public List<CardioEntryData> CardioEntries { get; set; } = new();
    public List<GroupWorkoutLiftSummary> Exercises { get; set; } = new();
}

public class GroupWorkoutLiftSummary
{
    public string LiftName { get; set; } = string.Empty;
    public int SetsCount { get; set; }
    public decimal TopWeight { get; set; }
    public int TopReps { get; set; }
}