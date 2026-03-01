using System.Reflection;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Imports.Application.Abstractions.Data;
using Finance.Modules.Imports.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace Finance.Modules.Imports.Infrastructure.Database;

public sealed class ImportsDbContext : DbContext, IUnitOfWork
{
    private readonly ICurrentTenant _currentTenant;

    public ImportsDbContext(DbContextOptions<ImportsDbContext> options, ICurrentTenant currentTenant)
        : base(options)
    {
        _currentTenant = currentTenant;
    }

    internal DbSet<ImportMapping> ImportMappings { get; set; }
    internal DbSet<ImportJob> ImportJobs { get; set; }
    internal DbSet<ImportStaging> ImportStaging { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schemas.Imports);
        modelBuilder.ApplyConfiguration(new ImportMappingConfiguration());
        modelBuilder.ApplyConfiguration(new ImportJobConfiguration());
        modelBuilder.ApplyConfiguration(new ImportStagingConfiguration());
        ApplyTenantQueryFilters(modelBuilder);
    }

    private void ApplyTenantQueryFilters(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ImportMapping>().HasQueryFilter(e => _currentTenant.TenantId != null && e.TenantId == _currentTenant.TenantId!.Value);
        modelBuilder.Entity<ImportJob>().HasQueryFilter(e => _currentTenant.TenantId != null && e.TenantId == _currentTenant.TenantId!.Value);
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
