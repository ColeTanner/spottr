using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Spottr.API.Models;

public class Groups
{
    [Key]
    public Guid GroupId { get; set; }
    
    [Required]
    [MaxLength(100)]
    public string GroupName { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string DayLength { get; set; } = string.Empty;
    
    [Required]
    public DateTime StartTimestamp { get; set; } = DateTime.UtcNow;
    
    [Required]
    public DateTime EndTimestamp { get; set; } = DateTime.UtcNow;
    
    [Required]
    [MaxLength(10)]
    public string JoinCode { get; set; } = string.Empty;
    
    [Required]
    [MaxLength(20)]
    public string ScoringPreference { get; set; } = string.Empty;

    public Guid CreatedById { get; set; }
    public User CreatedBy { get; set; } = null!;

    [Required]
    public string GroupType { get; set; } = string.Empty;
}