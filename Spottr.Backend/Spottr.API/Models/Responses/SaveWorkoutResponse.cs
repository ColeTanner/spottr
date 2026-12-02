namespace Spottr.API.Models.Responses;

public class SaveWorkoutResponse
{
    public Guid WorkoutId { get; set; }
    public int SetsSaved { get; set; }
    public int GroupsShared { get; set; }
    public List<GroupWorkoutPointsSummary> GroupPoints { get; set; } = new();
}

public class GroupWorkoutPointsSummary
{
    public Guid GroupId { get; set; }
    public string GroupName { get; set; } = string.Empty;
    public int PointsEarned { get; set; }
    public int PrCount { get; set; }
}