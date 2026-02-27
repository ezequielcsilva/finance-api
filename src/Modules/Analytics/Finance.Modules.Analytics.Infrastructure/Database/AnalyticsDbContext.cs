using System.Reflection;
using Finance.Common.Domain;
using Finance.Common.Application.Tenancy;
using Finance.Common.Infrastructure.Inbox;
using Finance.Modules.Analytics.Domain;
using Finance.Modules.Analytics.Infrastructure.Snapshots;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace Finance.Modules.Analytics.Infrastructure.Database;

public sealed class AnalyticsDbContext : DbContext
{
    private readonly ICurrentTenant _currentTenant;

    public AnalyticsDbContext(DbContextOptions<AnalyticsDbContext> options, ICurrentTenant currentTenant)
        : base(options)
    {
        _currentTenant = currentTenant;
    }

    internal DbSet<CashDailySnapshot> CashDailySnapshots { get; set; }
    internal DbSet<LedgerBalanceSnapshot> LedgerBalanceSnapshots { get; set; }
    internal DbSet<ObligationSnapshot> ObligationSnapshots { get; set; }
    internal DbSet<InboxMessage> InboxMessages { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schemas.Analytics);

        modelBuilder.ApplyConfiguration(new CashDailySnapshotConfiguration());
        modelBuilder.ApplyConfiguration(new LedgerBalanceSnapshotConfiguration());
        modelBuilder.ApplyConfiguration(new ObligationSnapshotConfiguration());
        modelBuilder.ApplyConfiguration(new InboxMessageConfiguration(Schemas.Analytics));
        modelBuilder.ApplyConfiguration(new InboxMessageConsumerConfiguration(Schemas.Analytics));

        modelBuilder.Entity<CashDailySnapshot>().HasQueryFilter(e => _currentTenant.TenantId != null && e.TenantId == _currentTenant.TenantId!.Value);
        modelBuilder.Entity<LedgerBalanceSnapshot>().HasQueryFilter(e => _currentTenant.TenantId != null && e.TenantId == _currentTenant.TenantId!.Value);
        modelBuilder.Entity<ObligationSnapshot>().HasQueryFilter(e => _currentTenant.TenantId != null && e.TenantId == _currentTenant.TenantId!.Value);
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
