namespace Spottr.API.Models;

public sealed record CardioEntryData(decimal? DistanceMiles, int DurationSeconds)
{
    public const string LiftType = "Cardio";

    public static bool IsCardioSet(WorkoutSet set) =>
        string.Equals(set.Lift.LiftType.Trim(), LiftType, StringComparison.OrdinalIgnoreCase);

    // On cardio rows only, Weight holds miles (0 means no distance entered) and Reps holds seconds.
    public WorkoutSet ToWorkoutSet(Guid workoutId, Guid liftId, int entryNumber) => new()
    {
        WorkoutId = workoutId,
        LiftId = liftId,
        SetNumber = entryNumber,
        Weight = DistanceMiles ?? 0m,
        Reps = DurationSeconds
    };

    public static List<CardioEntryData> FromWorkoutSets(IEnumerable<WorkoutSet> sets) =>
        sets.Where(IsCardioSet)
            .OrderBy(set => set.SetNumber)
            .ThenBy(set => set.Timestamp)
            .ThenBy(set => set.Id)
            .Select(set => new CardioEntryData(set.Weight == 0m ? null : set.Weight, set.Reps))
            .ToList();
}
