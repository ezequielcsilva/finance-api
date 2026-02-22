using Finance.Modules.Ledgers.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Finance.Modules.Ledgers.Infrastructure.TransferPlans;

internal sealed class TransferPlanConfiguration : IEntityTypeConfiguration<TransferPlan>
{
    public void Configure(EntityTypeBuilder<TransferPlan> builder)
    {
        builder.ToTable("transfer_plans");

        builder.HasKey(t => t.Id);

        builder.Property(t => t.Id)
            .HasColumnName("id");

        builder.Property(t => t.TenantId)
            .HasColumnName("tenant_id")
            .IsRequired();

        builder.Property(t => t.FromLedgerId)
            .HasColumnName("from_ledger_id")
            .IsRequired();

        builder.Property(t => t.ToLedgerId)
            .HasColumnName("to_ledger_id")
            .IsRequired();

        builder.Property(t => t.RuleType)
            .HasColumnName("rule_type")
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(t => t.DayOfMonth)
            .HasColumnName("day_of_month")
            .IsRequired();

        builder.Property(t => t.AmountType)
            .HasColumnName("amount_type")
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(t => t.FixedAmount)
            .HasColumnName("fixed_amount")
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(t => t.TransferKind)
            .HasColumnName("transfer_kind")
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(t => t.IsEnabled)
            .HasColumnName("is_enabled")
            .IsRequired();

        builder.Property(t => t.CreatedAtUtc)
            .HasColumnName("created_at_utc")
            .IsRequired();

        builder.HasIndex(t => new { t.TenantId, t.FromLedgerId, t.ToLedgerId });
    }
}
