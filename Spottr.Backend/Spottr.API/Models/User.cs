using System.ComponentModel.DataAnnotations;
namespace Spottr.API.Models;
//Adding a comment to see how the git will work on this.
public class User
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    [MaxLength(100)]
    public string Username { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [MaxLength(255)]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string PasswordHash { get; set; } = string.Empty;

    [Required]
    [MaxLength(10)]
    public string PreferredUnit { get; set; } = "lbs";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}