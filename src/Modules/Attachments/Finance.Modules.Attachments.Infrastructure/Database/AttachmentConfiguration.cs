using Finance.Modules.Attachments.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Finance.Modules.Attachments.Infrastructure.Database;

internal sealed class AttachmentConfiguration : IEntityTypeConfiguration<Attachment>
{
    public void Configure(EntityTypeBuilder<Attachment> builder)
    {
        builder.ToTable("attachments", Schemas.Attachments, t =>
        {
            t.HasCheckConstraint("chk_owner_type", "owner_type IN ('Transaction', 'Charge')");
        });

        builder.HasKey(a => a.Id);

        builder.Property(a => a.Id).HasColumnName("id");
        builder.Property(a => a.TenantId).HasColumnName("tenant_id").IsRequired();
        builder.Property(a => a.OwnerType).HasColumnName("owner_type").HasMaxLength(50).IsRequired();
        builder.Property(a => a.OwnerId).HasColumnName("owner_id").IsRequired();
        builder.Property(a => a.FileName).HasColumnName("file_name").HasMaxLength(500).IsRequired();
        builder.Property(a => a.ContentType).HasColumnName("content_type").HasMaxLength(100).IsRequired();
        builder.Property(a => a.SizeBytes).HasColumnName("size_bytes").IsRequired();
        builder.Property(a => a.StorageProvider).HasColumnName("storage_provider").HasMaxLength(20).IsRequired();
        builder.Property(a => a.StorageKey).HasColumnName("storage_key").HasMaxLength(500).IsRequired();
        builder.Property(a => a.CreatedAtUtc).HasColumnName("created_at_utc").IsRequired();

        builder.HasIndex(a => new { a.TenantId, a.OwnerType, a.OwnerId });
    }
}
