using Spottr.API.Data;

namespace Spottr.API.DataAccess.WorkoutDataAccess;

public interface IWorkoutWriter
{
}

public class WorkoutWriter : IWorkoutWriter
{
    private readonly AppDbContext _context;

    public WorkoutWriter(AppDbContext context)
    {
        _context = context;
    }
}