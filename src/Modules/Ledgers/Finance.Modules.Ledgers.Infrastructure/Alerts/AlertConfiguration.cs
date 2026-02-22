using Finance.Modules.Ledgers.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Finance.Modules.Ledgers.Infrastructure.Alerts;

internal sealed class AlertConfiguration : IEntityTypeConfiguration<Alert>
{
    public void Configure(EntityTypeBuilder<Alert> builder)
    {
        builder.ToTable("alerts");

        builder.HasKey(a => a.Id);

        builder.Property(a => a.Id)
            .HasColumnName("id");

        builder.Property(a => a.TenantId)
            .HasColumnName("tenant_id")
            .IsRequired();

        builder.Property(a => a.CreatedAtUtc)
            .HasColumnName("created_at_utc")
            .IsRequired();

        builder.Property(a => a.SnapshotHash)
            .HasColumnName("snapshot_hash")
            .IsRequired()
            .HasMaxLength(64);

        builder.Property(a => a.IsActive)
            .HasColumnName("is_active")
            .IsRequired();

        builder.Property(a => a.Severity)
            .HasColumnName("severity")
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(a => a.Code)
            .HasColumnName("code")
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(a => a.MessageTemplateKey)
            .HasColumnName("message_template_key")
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(a => a.Data)
            .HasColumnName("data")
            .HasColumnType("jsonb")
            .IsRequired();

        builder.Property(a => a.SuggestedActions)
            .HasColumnName("suggested_actions")
            .HasColumnType("jsonb")
            .IsRequired();

        builder.HasIndex(a => new { a.TenantId, a.IsActive, a.CreatedAtUtc });
    }
}
