using Finance.Modules.Tenancy.Domain.Subscriptions;
using Finance.Modules.Tenancy.Domain.Tenants;
using Finance.Modules.Tenancy.Domain.Plans;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Finance.Modules.Tenancy.Infrastructure.Subscriptions;

internal sealed class SubscriptionConfiguration : IEntityTypeConfiguration<Subscription>
{
    public void Configure(EntityTypeBuilder<Subscription> builder)
    {
        builder.ToTable("subscriptions");
        builder.HasKey(s => s.Id);
        builder.Property(s => s.Id).HasColumnName("id");
        builder.Property(s => s.TenantId).HasColumnName("tenant_id").IsRequired();
        builder.Property(s => s.PlanId).HasColumnName("plan_id").IsRequired();
        builder.Property(s => s.Status).HasColumnName("status").HasConversion<int>().IsRequired();
        builder.Property(s => s.StartedAtUtc).HasColumnName("started_at_utc").IsRequired();
        builder.Property(s => s.ExpiresAtUtc).HasColumnName("expires_at_utc");
        builder.Property(s => s.StripeCustomerId).HasColumnName("stripe_customer_id").HasMaxLength(100);
        builder.Property(s => s.StripeSubscriptionId).HasColumnName("stripe_subscription_id").HasMaxLength(100);
        builder.Property(s => s.CurrentPeriodStartUtc).HasColumnName("current_period_start_utc");
        builder.Property(s => s.CurrentPeriodEndUtc).HasColumnName("current_period_end_utc");
        builder.Property(s => s.CancelAtPeriodEnd).HasColumnName("cancel_at_period_end").IsRequired();

        builder.HasIndex(s => s.TenantId).IsUnique();
        builder.HasOne<Tenant>().WithMany().HasForeignKey(s => s.TenantId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne<Plan>().WithMany().HasForeignKey(s => s.PlanId).OnDelete(DeleteBehavior.Restrict);
    }
}
