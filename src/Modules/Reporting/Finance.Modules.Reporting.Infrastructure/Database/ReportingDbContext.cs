using System.Reflection;
using Finance.Common.Domain;
using Finance.Common.Application.Tenancy;
using Finance.Common.Infrastructure.Inbox;
using Finance.Modules.Reporting.Domain;
using Finance.Modules.Reporting.Infrastructure.Snapshots;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace Finance.Modules.Reporting.Infrastructure.Database;

public sealed class ReportingDbContext : DbContext
{
    private readonly ICurrentTenant _currentTenant;

    public ReportingDbContext(DbContextOptions<ReportingDbContext> options, ICurrentTenant currentTenant)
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
        modelBuilder.HasDefaultSchema(Schemas.Reporting);

        modelBuilder.ApplyConfiguration(new CashDailySnapshotConfiguration());
        modelBuilder.ApplyConfiguration(new LedgerBalanceSnapshotConfiguration());
        modelBuilder.ApplyConfiguration(new ObligationSnapshotConfiguration());
        modelBuilder.ApplyConfiguration(new InboxMessageConfiguration(Schemas.Reporting));
        modelBuilder.ApplyConfiguration(new InboxMessageConsumerConfiguration(Schemas.Reporting));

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
