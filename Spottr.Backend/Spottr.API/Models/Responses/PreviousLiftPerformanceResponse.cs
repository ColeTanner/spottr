namespace Spottr.API.Models.Responses;

public class PreviousLiftPerformanceResponse
{
    public Guid LiftId { get; set; }
    public string LiftName { get; set; } = string.Empty;
    public DateTime LastPerformedAt { get; set; }
    public decimal BestWeight { get; set; }
    public int BestReps { get; set; }
    public List<PreviousSetSummary> LastSets { get; set; } = new();
}

public class PreviousSetSummary
{
    public int SetNumber { get; set; }
    public decimal Weight { get; set; }
    public int Reps { get; set; }
}