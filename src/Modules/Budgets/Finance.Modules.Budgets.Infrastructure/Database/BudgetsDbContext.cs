using System.Reflection;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Budgets.Domain.BudgetTemplates;
using Finance.Modules.Budgets.Domain.CategoryBudgets;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace Finance.Modules.Budgets.Infrastructure.Database;

public sealed class BudgetsDbContext : DbContext, Finance.Modules.Budgets.Application.Abstractions.Data.IUnitOfWork
{
    private readonly ICurrentTenant _currentTenant;

    public BudgetsDbContext(DbContextOptions<BudgetsDbContext> options, ICurrentTenant currentTenant)
        : base(options)
    {
        _currentTenant = currentTenant;
    }

    internal DbSet<CategoryBudget> CategoryBudgets { get; set; }

    internal DbSet<BudgetTemplate> BudgetTemplates { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schemas.Budgets);
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        modelBuilder.Entity<CategoryBudget>().HasQueryFilter(e =>
            _currentTenant.TenantId != null && e.TenantId == _currentTenant.TenantId!.Value);
        modelBuilder.Entity<BudgetTemplate>().HasQueryFilter(e =>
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
                    if (tenantIdProperty is not null && tenantIdProperty.PropertyType == typeof(Guid))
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
