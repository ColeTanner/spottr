using System.ComponentModel.DataAnnotations;

namespace Spottr.API.Models.Requests.WorkoutRequests;

public class SaveWorkoutRequest
{
    [Required]
    public Guid UserId { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public int DurationSeconds { get; set; }
    public decimal TotalVolume { get; set; }
    public List<SaveWorkoutSetRequest> Sets { get; set; } = new();
    public List<CardioEntryData> CardioEntries { get; set; } = new();
    public List<Guid> GroupIds { get; set; } = new();

    public long GetRecordedDurationSeconds()
    {
        if (CardioEntries.Count == 0)
            return DurationSeconds;

        var cardioSeconds = CardioEntries.Sum(entry => (long)entry.DurationSeconds);
        // A mixed session's clock can already include time spent doing cardio.
        return Sets.Count == 0 ? cardioSeconds : Math.Max(DurationSeconds, cardioSeconds);
    }
}

public class SaveWorkoutSetRequest
{
    [Required]
    public Guid LiftId { get; set; }
    public int SetNumber { get; set; }
    public decimal Weight { get; set; }
    public int Reps { get; set; }
}