using Spottr.API.Data;

namespace Spottr.API.DataAccess.TrophyCaseDataAccess;

public interface ITrophyCaseReader
{
}

public class TrophyCaseReader : ITrophyCaseReader
{
    private readonly AppDbContext _context;

    public TrophyCaseReader(AppDbContext context)
    {
        _context = context;
    }
}