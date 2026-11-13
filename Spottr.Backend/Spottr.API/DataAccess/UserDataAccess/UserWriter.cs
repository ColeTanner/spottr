using System.Text.Json.Serialization;

namespace Spottr.API.DataAccess.UserDataAccess;
using Spottr.API.Data;
using Spottr.API.Models;

public interface IUserWriter
{
    Task<bool> CreateUser(User user);
}

public class UserWriter : IUserWriter
{
    AppDbContext _context;
    public UserWriter(AppDbContext context)
    {
        _context = context;
    }

    public async Task<bool> CreateUser(User user)
    {
        try
        {
            await _context.Users.AddAsync(user);
            int numEntriesWritten = await _context.SaveChangesAsync();
            return numEntriesWritten > 0;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }
}