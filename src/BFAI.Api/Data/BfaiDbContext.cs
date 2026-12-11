using Microsoft.EntityFrameworkCore;

namespace BFAI.Api.Data;

public sealed class BfaiDbContext(DbContextOptions<BfaiDbContext> options) : DbContext(options)
{
    public DbSet<Batch> Batches => Set<Batch>();
    public DbSet<TemperatureReading> TemperatureReadings => Set<TemperatureReading>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Batch>(e =>
        {
            e.Property(b => b.Name).HasMaxLength(200);
        });

        // Narrow table: one row per probe per sample. About 259,200 rows per 8-hour brew at 1 Hz with 9 probes.
        modelBuilder.Entity<TemperatureReading>(e =>
        {
            e.Property(r => r.ProbeId).HasMaxLength(32);
            e.HasIndex(r => new { r.BatchId, r.Timestamp });
        });
    }
}

public sealed class Batch
{
    public Guid Id { get; set; }
    public string Name { get; set; } = "";
    public DateTimeOffset StartedAt { get; set; }
    public DateTimeOffset? CompletedAt { get; set; }
}

public sealed class TemperatureReading
{
    public long Id { get; set; }
    public Guid BatchId { get; set; }
    public DateTimeOffset Timestamp { get; set; }
    public string ProbeId { get; set; } = "";
    public double Celsius { get; set; }
}
