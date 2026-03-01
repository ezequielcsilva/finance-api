using Finance.Modules.Imports.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Finance.Modules.Imports.Infrastructure.Database;

internal sealed class ImportMappingConfiguration : IEntityTypeConfiguration<ImportMapping>
{
    public void Configure(EntityTypeBuilder<ImportMapping> builder)
    {
        builder.ToTable("import_mappings", Schemas.Imports);

        builder.HasKey(m => m.Id);

        builder.Property(m => m.Id).HasColumnName("id");
        builder.Property(m => m.TenantId).HasColumnName("tenant_id").IsRequired();
        builder.Property(m => m.SourceKey).HasColumnName("source_key").HasMaxLength(100).IsRequired();
        builder.Property(m => m.DateColumn).HasColumnName("date_column").HasMaxLength(100).IsRequired(false);
        builder.Property(m => m.AmountColumn).HasColumnName("amount_column").HasMaxLength(100).IsRequired(false);
        builder.Property(m => m.DescriptionColumn).HasColumnName("description_column").HasMaxLength(100).IsRequired(false);
        builder.Property(m => m.CreatedAtUtc).HasColumnName("created_at_utc").IsRequired();

        builder.HasIndex(m => new { m.TenantId, m.SourceKey }).IsUnique();
    }
}
