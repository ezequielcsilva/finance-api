using Finance.Modules.Analytics.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Finance.Modules.Analytics.Infrastructure.Snapshots;

internal sealed class CashDailySnapshotConfiguration : IEntityTypeConfiguration<CashDailySnapshot>
{
    public void Configure(EntityTypeBuilder<CashDailySnapshot> builder)
    {
        builder.ToTable("cash_daily_snapshots");

        builder.HasKey(s => s.Id);

        builder.Property(s => s.Id)
            .HasColumnName("id");

        builder.Property(s => s.TenantId)
            .HasColumnName("tenant_id")
            .IsRequired();

        builder.Property(s => s.LedgerId)
            .HasColumnName("ledger_id")
            .IsRequired();

        builder.Property(s => s.Date)
            .HasColumnName("date")
            .HasConversion<DateOnly, DateOnlyConverter>()
            .IsRequired();

        builder.Property(s => s.Balance)
            .HasColumnName("balance")
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(s => s.BurnRate)
            .HasColumnName("burn_rate")
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(s => s.CreatedAtUtc)
            .HasColumnName("created_at_utc")
            .IsRequired();

        builder.HasIndex(s => new { s.TenantId, s.LedgerId, s.Date })
            .IsUnique();
    }
}

internal sealed class DateOnlyConverter : Microsoft.EntityFrameworkCore.Storage.ValueConversion.ValueConverter<DateOnly, DateTime>
{
    public DateOnlyConverter() : base(
        d => d.ToDateTime(TimeOnly.MinValue),
        d => DateOnly.FromDateTime(d))
    {
    }
}
