using Finance.Modules.Tenancy.Domain.Webhooks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Finance.Modules.Tenancy.Infrastructure.Webhooks;

internal sealed class WebhookDeliveryConfiguration : IEntityTypeConfiguration<WebhookDelivery>
{
    public void Configure(EntityTypeBuilder<WebhookDelivery> builder)
    {
        builder.ToTable("webhook_deliveries");

        builder.HasKey(d => d.Id);

        builder.Property(d => d.Id)
            .HasColumnName("id");

        builder.Property(d => d.TenantId)
            .HasColumnName("tenant_id")
            .IsRequired();

        builder.Property(d => d.SubscriptionId)
            .HasColumnName("subscription_id")
            .IsRequired();

        builder.HasOne(d => d.Subscription)
            .WithMany()
            .HasForeignKey(d => d.SubscriptionId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.Property(d => d.EventType)
            .HasColumnName("event_type")
            .IsRequired()
            .HasMaxLength(64);

        builder.Property(d => d.PayloadJson)
            .HasColumnName("payload_json")
            .IsRequired()
            .HasColumnType("jsonb");

        builder.Property(d => d.AttemptCount)
            .HasColumnName("attempt_count")
            .IsRequired();

        builder.Property(d => d.Status)
            .HasColumnName("status")
            .IsRequired()
            .HasConversion<int>();

        builder.Property(d => d.CreatedAtUtc)
            .HasColumnName("created_at_utc")
            .IsRequired();

        builder.Property(d => d.NextRetryAtUtc)
            .HasColumnName("next_retry_at_utc");

        builder.Property(d => d.LastAttemptAtUtc)
            .HasColumnName("last_attempt_at_utc");

        builder.Property(d => d.ResponseStatusCode)
            .HasColumnName("response_status_code");

        builder.Property(d => d.ResponseBody)
            .HasColumnName("response_body")
            .HasMaxLength(4096);

        builder.Property(d => d.ErrorMessage)
            .HasColumnName("error_message")
            .HasMaxLength(2048);
    }
}
