using System.ComponentModel.DataAnnotations;

namespace Spottr.API.Models;

public class Lift
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();
    [Required]
    public string LiftName { get; set; } = string.Empty;
    [Required]
    public string LiftType { get; set; } = string.Empty;
    [Required]
    public string MuscleGroup { get; set; } = string.Empty;
}