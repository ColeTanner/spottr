using System.ComponentModel.DataAnnotations;

namespace Spottr.API.Models.Requests.GroupRequests;

public class GroupRequest : IValidatableObject
{
    [Required, MaxLength(100)]
    public string GroupName { get; set; } = string.Empty;
    [Required, MaxLength(100)]
    public string DayLength { get; set; } = string.Empty;
    [Required]
    public DateTime? StartTimestamp { get; set; } = DateTime.Now;
    [Required]
    public DateTime? EndTimestamp { get; set; }
    [Required, MaxLength(10)]
    public string JoinCode { get; set; } = string.Empty;
    [Required, MaxLength(20)]
    public string ScoringPreference { get; set; } = string.Empty;
    public Guid CreatedById { get; set; }
    [Required]
    public string GroupType { get; set; } = string.Empty;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (CreatedById == Guid.Empty)
            yield return new ValidationResult("A creator is required.", [nameof(CreatedById)]);

        foreach (var date in new[] { StartTimestamp, EndTimestamp })
        {
            if (date.HasValue && date.Value.Kind != DateTimeKind.Utc)
            {
                yield return new ValidationResult("Dates and times must be UTC (use the Z suffix).");
                break;
            }
        }

        if (StartTimestamp > EndTimestamp)
            yield return new ValidationResult("End timestamp must not precede start timestamp.");
    }
}