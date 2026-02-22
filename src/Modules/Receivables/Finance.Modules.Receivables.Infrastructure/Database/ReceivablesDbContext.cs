using System.Reflection;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Receivables.Application.Abstractions.Data;
using Finance.Modules.Receivables.Domain.Customers;
using Finance.Modules.Receivables.Domain.Receivables;
using Finance.Modules.Receivables.Infrastructure.Customers;
using Finance.Modules.Receivables.Infrastructure.Receivables;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Finance.Modules.Receivables.Infrastructure.Database;

public sealed class ReceivablesDbContext : DbContext, IUnitOfWork
{
    private readonly ICurrentTenant _currentTenant;

    public ReceivablesDbContext(DbContextOptions<ReceivablesDbContext> options, ICurrentTenant currentTenant)
        : base(options)
    {
        _currentTenant = currentTenant;
    }

    internal DbSet<Customer> Customers { get; set; }
    internal DbSet<Receivable> Receivables { get; set; }
    internal DbSet<ReceivablePayment> ReceivablePayments { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schemas.Receivables);

        modelBuilder.ApplyConfiguration(new CustomerConfiguration());
        modelBuilder.ApplyConfiguration(new ReceivableConfiguration());
        modelBuilder.ApplyConfiguration(new ReceivablePaymentConfiguration());
        ApplyTenantQueryFilters(modelBuilder);
    }

    private void ApplyTenantQueryFilters(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Customer>().HasQueryFilter(e =>
            _currentTenant.TenantId != null && e.TenantId == _currentTenant.TenantId!.Value);
        modelBuilder.Entity<Receivable>().HasQueryFilter(e =>
            _currentTenant.TenantId != null && e.TenantId == _currentTenant.TenantId!.Value);
        modelBuilder.Entity<ReceivablePayment>().HasQueryFilter(e =>
            _currentTenant.TenantId != null && e.TenantId == _currentTenant.TenantId!.Value);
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
