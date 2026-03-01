using Finance.Modules.Tenancy.Domain.BusinessEntities;
using Finance.Modules.Tenancy.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Finance.Modules.Tenancy.Infrastructure.BusinessEntities;

internal sealed class BusinessEntityConfiguration : IEntityTypeConfiguration<BusinessEntity>
{
    public void Configure(EntityTypeBuilder<BusinessEntity> builder)
    {
        builder.ToTable("business_entities", Schemas.Tenancy);

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Id).HasColumnName("id");
        builder.Property(e => e.TenantId).HasColumnName("tenant_id").IsRequired();
        builder.Property(e => e.Name).HasColumnName("name").IsRequired().HasMaxLength(200);
        builder.Property(e => e.Document).HasColumnName("document").HasMaxLength(32);
        builder.Property(e => e.IsActive).HasColumnName("is_active").IsRequired().HasDefaultValue(true);
        builder.Property(e => e.CreatedAtUtc).HasColumnName("created_at_utc").IsRequired();
        builder.Property(e => e.UpdatedAtUtc).HasColumnName("updated_at_utc");

        builder.HasIndex(e => e.TenantId).HasDatabaseName("ix_business_entities_tenant_id");
        builder.HasIndex(e => new { e.TenantId, e.Document })
            .HasDatabaseName("ux_business_entities_tenant_document")
            .IsUnique()
            .HasFilter("document IS NOT NULL");
    }
}
