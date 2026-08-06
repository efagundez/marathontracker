using MarathonTracker.API.Entities;
using Microsoft.EntityFrameworkCore;

namespace MarathonTracker.API.Data;

public class MarathonDbContext : DbContext
{
    public MarathonDbContext(DbContextOptions<MarathonDbContext> options) : base(options) { }

    public DbSet<Runner> Runners => Set<Runner>();
    public DbSet<Checkpoint> Checkpoints => Set<Checkpoint>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        modelBuilder.Entity<Runner>()
            .Property(r => r.Status)
            .HasConversion<string>();

        modelBuilder.Entity<Checkpoint>()
            .Property(c => c.Type)
            .HasConversion<string>();
    }
}
