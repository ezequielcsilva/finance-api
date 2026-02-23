using Finance.Modules.Ledgers.Domain.CostCenters;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Finance.Modules.Ledgers.Infrastructure.CostCenters;

internal sealed class CostCenterConfiguration : IEntityTypeConfiguration<CostCenter>
{
    public void Configure(EntityTypeBuilder<CostCenter> builder)
    {
        builder.ToTable("cost_centers");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Id).HasColumnName("id");
        builder.Property(c => c.TenantId).HasColumnName("tenant_id").IsRequired();
        builder.Property(c => c.Name).HasColumnName("name").IsRequired().HasMaxLength(100);
        builder.Property(c => c.Code).HasColumnName("code").IsRequired().HasMaxLength(20);
        builder.Property(c => c.CreatedAtUtc).HasColumnName("created_at_utc").IsRequired();

        builder.HasIndex(c => new { c.TenantId, c.Code }).IsUnique();
    }
}
