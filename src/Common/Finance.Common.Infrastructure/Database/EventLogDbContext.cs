using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Finance.Common.Infrastructure.Database;

public sealed class EventLogDbContext : DbContext
{
    public EventLogDbContext(DbContextOptions<EventLogDbContext> options)
        : base(options)
    {
    }

    internal DbSet<EventLogEntity> EventLog { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schemas.Common);
        modelBuilder.ApplyConfiguration(new EventLogConfiguration());
    }
}
