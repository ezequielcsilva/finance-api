using Finance.Modules.Analytics.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Finance.Modules.Analytics.Infrastructure.Snapshots;

internal sealed class LedgerBalanceSnapshotConfiguration : IEntityTypeConfiguration<LedgerBalanceSnapshot>
{
    public void Configure(EntityTypeBuilder<LedgerBalanceSnapshot> builder)
    {
        builder.ToTable("ledger_balance_snapshots");

        builder.HasKey(x => new { x.TenantId, x.LedgerId });

        builder.Property(x => x.LedgerName).IsRequired().HasMaxLength(500);
        builder.Property(x => x.LedgerType).HasDefaultValue(0);
        builder.Property(x => x.Balance).HasPrecision(18, 2);
    }
}
