using System.ComponentModel.DataAnnotations;

namespace Spottr.API.Models;

public class TrophyCase
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    public Guid GroupId { get; set; }
    public Groups Group { get; set; } = null!;
    [Required]
    public string TrophyName { get; set; } = string.Empty;
    public string? BadgeIconUrl { get; set; }
    public DateTime AwardedAt { get; set; } = DateTime.UtcNow;
    public Guid SprintSeasonId { get; set; }
}