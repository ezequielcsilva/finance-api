using System.Reflection;
using Finance.Common.Domain;
using Finance.Common.Application.Tenancy;
using Finance.Common.Infrastructure.Outbox;
using Finance.Modules.Tenancy.Application.Abstractions.Data;
using Finance.Modules.Tenancy.Domain.Billing;
using Finance.Modules.Tenancy.Domain.BusinessEntities;
using Finance.Modules.Tenancy.Domain.Memberships;
using Finance.Modules.Tenancy.Domain.Plans;
using Finance.Modules.Tenancy.Domain.Subscriptions;
using Finance.Modules.Tenancy.Domain.Tenants;
using Finance.Modules.Tenancy.Domain.UserProfiles;
using Finance.Modules.Tenancy.Domain.Webhooks;
using Finance.Modules.Tenancy.Infrastructure.Memberships;
using Finance.Modules.Tenancy.Infrastructure.Plans;
using Finance.Modules.Tenancy.Infrastructure.Subscriptions;
using Finance.Modules.Tenancy.Infrastructure.BusinessEntities;
using Finance.Modules.Tenancy.Infrastructure.Billing;
using Finance.Modules.Tenancy.Infrastructure.Tenants;
using Finance.Modules.Tenancy.Infrastructure.Webhooks;
using Finance.Modules.Tenancy.Infrastructure.UserProfiles;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace Finance.Modules.Tenancy.Infrastructure.Database;

public sealed class TenancyDbContext : DbContext, IUnitOfWork
{
    private readonly ICurrentTenant _currentTenant;

    public TenancyDbContext(DbContextOptions<TenancyDbContext> options, ICurrentTenant currentTenant)
        : base(options)
    {
        _currentTenant = currentTenant;
    }

    internal DbSet<Tenant> Tenants { get; set; }

    internal DbSet<BusinessEntity> BusinessEntities { get; set; }

    internal DbSet<Membership> Memberships { get; set; }

    internal DbSet<UserProfile> UserProfiles { get; set; }

    internal DbSet<Plan> Plans { get; set; }

    internal DbSet<PlanEntitlements> PlanEntitlements { get; set; }

    internal DbSet<Subscription> Subscriptions { get; set; }

    internal DbSet<WebhookSubscription> WebhookSubscriptions { get; set; }

    internal DbSet<WebhookDelivery> WebhookDeliveries { get; set; }

    internal DbSet<BillingWebhookEvent> BillingWebhookEvents { get; set; }

    internal DbSet<OutboxMessage> OutboxMessages { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schemas.Tenancy);

        modelBuilder.ApplyConfiguration(new TenantConfiguration());
        modelBuilder.ApplyConfiguration(new BusinessEntityConfiguration());
        modelBuilder.ApplyConfiguration(new MembershipConfiguration());
        modelBuilder.ApplyConfiguration(new UserProfileConfiguration());
        modelBuilder.ApplyConfiguration(new PlanConfiguration());
        modelBuilder.ApplyConfiguration(new PlanEntitlementsConfiguration());
        modelBuilder.ApplyConfiguration(new SubscriptionConfiguration());
        modelBuilder.ApplyConfiguration(new WebhookSubscriptionConfiguration());
        modelBuilder.ApplyConfiguration(new WebhookDeliveryConfiguration());
        modelBuilder.ApplyConfiguration(new BillingWebhookEventConfiguration());
        modelBuilder.ApplyConfiguration(new OutboxMessageConfiguration(Schemas.Tenancy));
        modelBuilder.ApplyConfiguration(new OutboxMessageConsumerConfiguration(Schemas.Tenancy));

        modelBuilder.Entity<Membership>().HasQueryFilter(e => _currentTenant.TenantId != null && e.TenantId == _currentTenant.TenantId!.Value);
        modelBuilder.Entity<Subscription>().HasQueryFilter(e => _currentTenant.TenantId != null && e.TenantId == _currentTenant.TenantId!.Value);
        modelBuilder.Entity<WebhookSubscription>().HasQueryFilter(e => _currentTenant.TenantId != null && e.TenantId == _currentTenant.TenantId!.Value);
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        Guid? tenantId = _currentTenant.TenantId;

        if (tenantId.HasValue)
        {
            foreach (EntityEntry<ITenantEntity> entry in ChangeTracker.Entries<ITenantEntity>())
            {
                if (entry.State == EntityState.Added)
                {
                    PropertyInfo? tenantIdProperty = entry.Entity.GetType().GetProperty("TenantId");
                    if (tenantIdProperty != null && tenantIdProperty.PropertyType == typeof(Guid))
                    {
                        var currentValue = (Guid)tenantIdProperty.GetValue(entry.Entity)!;
                        if (currentValue == Guid.Empty)
                        {
                            tenantIdProperty.SetValue(entry.Entity, tenantId.Value);
                        }
                    }
                }
            }
        }

        return base.SaveChangesAsync(cancellationToken);
    }
}
