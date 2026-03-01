using Finance.Modules.Reminders.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Finance.Modules.Reminders.Infrastructure.Database;

internal sealed class ReminderConfiguration : IEntityTypeConfiguration<Reminder>
{
    public void Configure(EntityTypeBuilder<Reminder> builder)
    {
        builder.ToTable("reminders", Schemas.Reminders, t =>
        {
            t.HasCheckConstraint("chk_owner_type", "owner_type IN ('Transaction', 'Charge')");
            t.HasCheckConstraint("chk_status", "status IN ('Pending', 'Triggered')");
        });

        builder.HasKey(r => r.Id);

        builder.Property(r => r.Id).HasColumnName("id");
        builder.Property(r => r.TenantId).HasColumnName("tenant_id").IsRequired();
        builder.Property(r => r.OwnerType).HasColumnName("owner_type").HasMaxLength(50).IsRequired();
        builder.Property(r => r.OwnerId).HasColumnName("owner_id").IsRequired();
        builder.Property(r => r.RemindAtUtc).HasColumnName("remind_at_utc").IsRequired();
        builder.Property(r => r.Message).HasColumnName("message").HasMaxLength(500);
        builder.Property(r => r.Status).HasColumnName("status").HasMaxLength(20).IsRequired();
        builder.Property(r => r.CreatedAtUtc).HasColumnName("created_at_utc").IsRequired();
        builder.Property(r => r.TriggeredAtUtc).HasColumnName("triggered_at_utc");

        builder.HasIndex(r => new { r.TenantId, r.OwnerType, r.OwnerId });
    }
}
