using System.Reflection;
using Finance.Common.Domain;
using Finance.Common.Application.Tenancy;
using Finance.Common.Infrastructure.Outbox;
using Finance.Modules.Tenants.Application.Abstractions.Data;
using Finance.Modules.Tenants.Domain;
using Finance.Modules.Tenants.Infrastructure.Memberships;
using Finance.Modules.Tenants.Infrastructure.Subscriptions;
using Finance.Modules.Tenants.Infrastructure.Tenants;
using Finance.Modules.Tenants.Infrastructure.Webhooks;
using Finance.Modules.Tenants.Infrastructure.UserProfiles;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace Finance.Modules.Tenants.Infrastructure.Database;

public sealed class TenancyDbContext : DbContext, IUnitOfWork
{
    private readonly ICurrentTenant _currentTenant;

    public TenancyDbContext(DbContextOptions<TenancyDbContext> options, ICurrentTenant currentTenant)
        : base(options)
    {
        _currentTenant = currentTenant;
    }

    internal DbSet<Tenant> Tenants { get; set; }

    internal DbSet<Membership> Memberships { get; set; }

    internal DbSet<UserProfile> UserProfiles { get; set; }

    internal DbSet<Subscription> Subscriptions { get; set; }

    internal DbSet<WebhookSubscription> WebhookSubscriptions { get; set; }

    internal DbSet<WebhookDelivery> WebhookDeliveries { get; set; }

    internal DbSet<OutboxMessage> OutboxMessages { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schemas.Tenancy);

        modelBuilder.ApplyConfiguration(new TenantConfiguration());
        modelBuilder.ApplyConfiguration(new MembershipConfiguration());
        modelBuilder.ApplyConfiguration(new UserProfileConfiguration());
        modelBuilder.ApplyConfiguration(new SubscriptionConfiguration());
        modelBuilder.ApplyConfiguration(new WebhookSubscriptionConfiguration());
        modelBuilder.ApplyConfiguration(new WebhookDeliveryConfiguration());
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
