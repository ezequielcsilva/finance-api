using System.Reflection;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Attachments.Application.Abstractions.Data;
using Finance.Modules.Attachments.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace Finance.Modules.Attachments.Infrastructure.Database;

public sealed class AttachmentsDbContext : DbContext, IUnitOfWork
{
    private readonly ICurrentTenant _currentTenant;

    public AttachmentsDbContext(DbContextOptions<AttachmentsDbContext> options, ICurrentTenant currentTenant)
        : base(options)
    {
        _currentTenant = currentTenant;
    }

    internal DbSet<Attachment> Attachments { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schemas.Attachments);
        modelBuilder.ApplyConfiguration(new AttachmentConfiguration());
        ApplyTenantQueryFilters(modelBuilder);
    }

    private void ApplyTenantQueryFilters(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Attachment>().HasQueryFilter(e => _currentTenant.TenantId != null && e.TenantId == _currentTenant.TenantId!.Value);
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
