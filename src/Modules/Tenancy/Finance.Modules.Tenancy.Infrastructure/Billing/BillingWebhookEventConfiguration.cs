using Finance.Modules.Tenancy.Domain.Billing;
using Finance.Modules.Tenancy.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Finance.Modules.Tenancy.Infrastructure.Billing;

internal sealed class BillingWebhookEventConfiguration : IEntityTypeConfiguration<BillingWebhookEvent>
{
    public void Configure(EntityTypeBuilder<BillingWebhookEvent> builder)
    {
        builder.ToTable("billing_webhook_events", Schemas.Tenancy);
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id");
        builder.Property(x => x.ProviderKey).HasColumnName("provider_key").HasMaxLength(50);
        builder.Property(x => x.ExternalEventId).HasColumnName("external_event_id").HasMaxLength(256);
        builder.Property(x => x.ProcessedAtUtc).HasColumnName("processed_at_utc");
        builder.HasIndex(x => new { x.ProviderKey, x.ExternalEventId }).IsUnique().HasDatabaseName("ix_billing_webhook_events_provider_event");
    }
}
