using Finance.Modules.Ledgers.Domain.Reconciliation;
using Finance.Modules.Ledgers.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Finance.Modules.Ledgers.Infrastructure.Reconciliation;

internal sealed class ReconciliationDiscrepancyConfiguration : IEntityTypeConfiguration<ReconciliationDiscrepancy>
{
    public void Configure(EntityTypeBuilder<ReconciliationDiscrepancy> builder)
    {
        builder.ToTable("reconciliation_discrepancies", Schemas.Ledger);

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id");
        builder.Property(x => x.TenantId).HasColumnName("tenant_id");
        builder.Property(x => x.AccountId).HasColumnName("account_id");
        builder.Property(x => x.DiscrepancyType).HasColumnName("discrepancy_type");
        builder.Property(x => x.TransactionIdsJson).HasColumnName("transaction_ids_json").HasMaxLength(500);
        builder.Property(x => x.Amount).HasColumnName("amount").HasPrecision(19, 4);
        builder.Property(x => x.OccurredDate).HasColumnName("occurred_date");
        builder.Property(x => x.Description).HasColumnName("description").HasMaxLength(500);
        builder.Property(x => x.DetectedAtUtc).HasColumnName("detected_at_utc");
        builder.Property(x => x.Status).HasColumnName("status");

        builder.HasIndex(x => new { x.TenantId, x.AccountId, x.DetectedAtUtc });
    }
}
