using System.ComponentModel.DataAnnotations;

namespace Spottr.API.Models;

public class GroupWorkout
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid GroupId { get; set; }
    public Groups Group { get; set; } = null!;
    public Guid WorkoutId { get; set; }
    public Workout Workout { get; set; } = null!;
    public int PointsEarned { get; set; }
    public int PrCount { get; set; }
    public DateTime SharedAt { get; set; } = DateTime.UtcNow;
}