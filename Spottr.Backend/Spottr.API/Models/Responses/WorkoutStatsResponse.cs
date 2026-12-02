namespace Spottr.API.Models.Responses;

public class WorkoutSetSummary
{
    public Guid LiftId { get; set; }
    public string LiftName { get; set; } = string.Empty;
    public string MuscleGroup { get; set; } = string.Empty;
    public int SetNumber { get; set; }
    public decimal Weight { get; set; }
    public int Reps { get; set; }
}

public class WorkoutStatsResponse
{
    public Guid WorkoutId { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    public int DurationSeconds { get; set; }
    public decimal TotalVolume { get; set; }
    public string? ProofPhotoUrl { get; set; }
    public string Status { get; set; } = string.Empty;
    public List<CardioEntryData> CardioEntries { get; set; } = new();
    public List<WorkoutSetSummary> Sets { get; set; } = new();
}