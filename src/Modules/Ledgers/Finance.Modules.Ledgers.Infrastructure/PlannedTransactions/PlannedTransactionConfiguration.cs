using Finance.Modules.Ledgers.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Finance.Modules.Ledgers.Infrastructure.PlannedTransactions;

internal sealed class PlannedTransactionConfiguration : IEntityTypeConfiguration<PlannedTransaction>
{
    public void Configure(EntityTypeBuilder<PlannedTransaction> builder)
    {
        builder.ToTable("planned_transactions");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Id)
            .HasColumnName("id");

        builder.Property(p => p.TenantId)
            .HasColumnName("tenant_id")
            .IsRequired();

        builder.Property(p => p.LedgerId)
            .HasColumnName("ledger_id")
            .IsRequired();

        builder.Property(p => p.Amount)
            .HasColumnName("amount")
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(p => p.PlannedDate)
            .HasColumnName("planned_date")
            .HasConversion(new DateOnlyConverter())
            .IsRequired();

        builder.Property(p => p.SourceType)
            .HasColumnName("source_type")
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(p => p.SourceId)
            .HasColumnName("source_id");

        builder.Property(p => p.Status)
            .HasColumnName("status")
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(p => p.LinkedTransactionId)
            .HasColumnName("linked_transaction_id");

        builder.Property(p => p.CreatedAtUtc)
            .HasColumnName("created_at_utc")
            .IsRequired();

        builder.HasIndex(p => new { p.TenantId, p.LedgerId, p.PlannedDate });
        builder.HasIndex(p => new { p.TenantId, p.SourceType, p.SourceId, p.PlannedDate });
    }
}

internal sealed class DateOnlyConverter : ValueConverter<DateOnly, DateTime>
{
    public DateOnlyConverter()
        : base(
            d => d.ToDateTime(TimeOnly.MinValue),
            d => DateOnly.FromDateTime(d))
    {
    }
}
