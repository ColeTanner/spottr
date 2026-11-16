using System.ComponentModel.DataAnnotations;

namespace Spottr.API.Models;

public class Workout
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    public DateTime StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    public int DurationSeconds { get; set; }
    public decimal TotalVolume { get; set; }
    public string? ProofPhotoUrl { get; set; }
    [Required]
    public string Status { get; set; } = string.Empty;
}