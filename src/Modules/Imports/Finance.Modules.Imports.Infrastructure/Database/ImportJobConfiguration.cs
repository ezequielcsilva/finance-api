using Finance.Modules.Imports.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Finance.Modules.Imports.Infrastructure.Database;

internal sealed class ImportJobConfiguration : IEntityTypeConfiguration<ImportJob>
{
    public void Configure(EntityTypeBuilder<ImportJob> builder)
    {
        builder.ToTable("import_jobs", Schemas.Imports, t =>
        {
            t.HasCheckConstraint("chk_import_dest", "account_id IS NOT NULL OR card_id IS NOT NULL");
        });

        builder.HasKey(j => j.Id);

        builder.Property(j => j.Id).HasColumnName("id");
        builder.Property(j => j.TenantId).HasColumnName("tenant_id").IsRequired();
        builder.Property(j => j.FileName).HasColumnName("file_name").HasMaxLength(500).IsRequired();
        builder.Property(j => j.AccountId).HasColumnName("account_id");
        builder.Property(j => j.CardId).HasColumnName("card_id");
        builder.Property(j => j.MappingId).HasColumnName("mapping_id");
        builder.Property(j => j.SourceKey).HasColumnName("source_key").HasMaxLength(100).IsRequired();
        builder.Property(j => j.OriginalFileHash).HasColumnName("original_file_hash").HasMaxLength(64).IsRequired();
        builder.Property(j => j.Status).HasColumnName("status").HasMaxLength(50).IsRequired();
        builder.Property(j => j.CreatedAtUtc).HasColumnName("created_at_utc").IsRequired();
        builder.Property(j => j.CompletedAtUtc).HasColumnName("completed_at_utc");

        builder.HasOne<ImportMapping>()
            .WithMany()
            .HasForeignKey(j => j.MappingId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
