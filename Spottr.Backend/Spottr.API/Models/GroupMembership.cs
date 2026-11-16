using System.ComponentModel.DataAnnotations;

namespace Spottr.API.Models;

public class GroupMembership
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    public Guid GroupId { get; set; }
    public Groups Group { get; set; } = null!;
    [Required]
    public string Role { get; set; } = string.Empty;
    public DateTime JoinedAt { get; set; } = DateTime.UtcNow;
    public bool ActiveStatus { get; set; } = true;
}