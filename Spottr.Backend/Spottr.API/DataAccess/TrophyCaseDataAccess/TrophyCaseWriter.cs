using Spottr.API.Data;

namespace Spottr.API.DataAccess.TrophyCaseDataAccess;

public interface ITrophyCaseWriter
{
}

public class TrophyCaseWriter : ITrophyCaseWriter
{
    private readonly AppDbContext _context;

    public TrophyCaseWriter(AppDbContext context)
    {
        _context = context;
    }
}