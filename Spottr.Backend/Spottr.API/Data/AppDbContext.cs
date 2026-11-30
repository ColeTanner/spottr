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
    public DbSet<Groups> Groups { get; set; }
    public DbSet<GroupMembership> GroupMemberships { get; set; }
    
    public DbSet<GroupWorkout> GroupWorkouts { get; set; }
    public DbSet<Workout> Workouts { get; set; }
    public DbSet<WorkoutSet> WorkoutSets { get; set; }
    public DbSet<Lift> Lifts { get; set; }
    public DbSet<TrophyCase> TrophyCase { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Groups>()
            .HasOne(group => group.CreatedBy)
            .WithMany()
            .HasForeignKey(group => group.CreatedById)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<WorkoutSet>()
            .HasOne(workoutSet => workoutSet.Lift)
            .WithMany()
            .HasForeignKey(workoutSet => workoutSet.LiftId)
            .OnDelete(DeleteBehavior.Restrict);

        base.OnModelCreating(modelBuilder);
    }
}
