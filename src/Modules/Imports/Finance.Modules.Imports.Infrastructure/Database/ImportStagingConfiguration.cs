using Finance.Modules.Imports.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Finance.Modules.Imports.Infrastructure.Database;

internal sealed class ImportStagingConfiguration : IEntityTypeConfiguration<ImportStaging>
{
    public void Configure(EntityTypeBuilder<ImportStaging> builder)
    {
        builder.ToTable("import_staging", Schemas.Imports);

        builder.HasKey(s => s.Id);

        builder.Property(s => s.Id).HasColumnName("id");
        builder.Property(s => s.JobId).HasColumnName("job_id").IsRequired();
        builder.Property(s => s.RowIndex).HasColumnName("row_index").IsRequired();
        builder.Property(s => s.OccurredAtUtc).HasColumnName("occurred_at_utc").IsRequired();
        builder.Property(s => s.Amount).HasColumnName("amount").HasPrecision(18, 2).IsRequired();
        builder.Property(s => s.Description)
            .HasColumnName("description").HasMaxLength(500).IsRequired(false)
            .HasConversion(s => string.IsNullOrEmpty(s) ? null : s, v => v ?? string.Empty);
        builder.Property(s => s.DescriptionNormalized)
            .HasColumnName("description_normalized").HasMaxLength(500).IsRequired(false)
            .HasConversion(s => string.IsNullOrEmpty(s) ? null : s, v => v ?? string.Empty);
        builder.Property(s => s.CategoryId).HasColumnName("category_id");
        builder.Property(s => s.DuplicateOfId).HasColumnName("duplicate_of_id");
        builder.Property(s => s.DedupHash)
            .HasColumnName("dedup_hash").HasMaxLength(64).IsRequired(false)
            .HasConversion(s => string.IsNullOrEmpty(s) ? null : s, v => v ?? string.Empty);
        builder.Property(s => s.RawLineJson)
            .HasColumnName("raw_line_json").HasColumnType("jsonb").IsRequired(false)
            .HasConversion(s => string.IsNullOrEmpty(s) ? null : s, v => v ?? string.Empty);

        builder.HasOne<ImportJob>()
            .WithMany()
            .HasForeignKey(s => s.JobId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<ImportStaging>()
            .WithMany()
            .HasForeignKey(s => s.DuplicateOfId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasIndex(s => new { s.JobId, s.DedupHash })
            .HasFilter("dedup_hash IS NOT NULL");
    }
}
