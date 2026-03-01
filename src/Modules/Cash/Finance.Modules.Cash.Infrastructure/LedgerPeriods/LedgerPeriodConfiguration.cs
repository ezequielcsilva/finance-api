using Finance.Modules.Cash.Domain.LedgerPeriods;
using Finance.Modules.Cash.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Finance.Modules.Cash.Infrastructure.LedgerPeriods;

internal sealed class LedgerPeriodConfiguration : IEntityTypeConfiguration<LedgerPeriod>
{
    public void Configure(EntityTypeBuilder<LedgerPeriod> builder)
    {
        builder.ToTable("ledger_periods", Schemas.Cash);

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Id).HasColumnName("id");
        builder.Property(p => p.TenantId).HasColumnName("tenant_id").IsRequired();
        builder.Property(p => p.LedgerId).HasColumnName("ledger_id").IsRequired();
        builder.Property(p => p.Year).HasColumnName("year").IsRequired();
        builder.Property(p => p.Month).HasColumnName("month").IsRequired();
        builder.Property(p => p.IsClosed).HasColumnName("is_closed").IsRequired();
        builder.Property(p => p.ClosedAtUtc).HasColumnName("closed_at_utc");
        builder.Property(p => p.ClosedByUserId).HasColumnName("closed_by_user_id");
        builder.Property(p => p.CreatedAtUtc).HasColumnName("created_at_utc").IsRequired();

        builder.HasIndex(p => new { p.TenantId, p.LedgerId, p.Year, p.Month })
            .IsUnique();
    }
}
