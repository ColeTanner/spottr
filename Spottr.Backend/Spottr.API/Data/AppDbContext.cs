using Microsoft.EntityFrameworkCore;
using Spottr.API.Models;

namespace Spottr.API.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }
    
    public DbSet<User> Users { get; set; }
}
