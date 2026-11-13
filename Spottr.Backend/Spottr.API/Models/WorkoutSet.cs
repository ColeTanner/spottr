using System.ComponentModel.DataAnnotations;

namespace Spottr.API.Models;

public class WorkoutSet
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid WorkoutId { get; set; }
    public Workout Workout { get; set; } = null!;
    public Guid LiftId { get; set; }
    public Lift Lift { get; set; } = null!;
    public int SetNumber { get; set; }
    public decimal Weight { get; set; }
    public int Reps { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}