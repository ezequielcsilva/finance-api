using System.Reflection;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Taxonomy.Application.Abstractions.Data;
using Finance.Modules.Taxonomy.Domain.Categories;
using Finance.Modules.Taxonomy.Domain.Tags;
using Finance.Modules.Taxonomy.Infrastructure.Categories;
using Finance.Modules.Taxonomy.Infrastructure.Tags;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace Finance.Modules.Taxonomy.Infrastructure.Database;

public sealed class TaxonomyDbContext : DbContext, IUnitOfWork
{
    private readonly ICurrentTenant _currentTenant;

    public TaxonomyDbContext(DbContextOptions<TaxonomyDbContext> options, ICurrentTenant currentTenant)
        : base(options)
    {
        _currentTenant = currentTenant;
    }

    internal DbSet<Category> Categories { get; set; }

    internal DbSet<Tag> Tags { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schemas.Taxonomy);

        modelBuilder.ApplyConfiguration(new CategoryConfiguration());
        modelBuilder.ApplyConfiguration(new TagConfiguration());

        modelBuilder.Entity<Category>().HasQueryFilter(e => _currentTenant.TenantId != null && e.TenantId == _currentTenant.TenantId!.Value);
        modelBuilder.Entity<Tag>().HasQueryFilter(e => _currentTenant.TenantId != null && e.TenantId == _currentTenant.TenantId!.Value);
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
