using System.Reflection;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Common.Infrastructure.Inbox;
using Finance.Common.Infrastructure.Outbox;
using Finance.Modules.Pockets.Application.Abstractions.Data;
using Finance.Modules.Pockets.Domain.Idempotency;
using Finance.Modules.Pockets.Domain.Pockets;
using Finance.Modules.Pockets.Infrastructure.Idempotency;
using Finance.Modules.Pockets.Infrastructure.Pockets;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace Finance.Modules.Pockets.Infrastructure.Database;

public sealed class PocketsDbContext : DbContext, IUnitOfWork
{
    private readonly ICurrentTenant _currentTenant;

    public PocketsDbContext(DbContextOptions<PocketsDbContext> options, ICurrentTenant currentTenant)
        : base(options)
    {
        _currentTenant = currentTenant;
    }

    internal DbSet<Pocket> Pockets { get; set; }

    internal DbSet<IdempotencyKey> IdempotencyKeys { get; set; }

    internal DbSet<OutboxMessage> OutboxMessages { get; set; }

    internal DbSet<InboxMessage> InboxMessages { get; set; }

    internal DbSet<OutboxMessageConsumer> OutboxMessageConsumers { get; set; }

    internal DbSet<InboxMessageConsumer> InboxMessageConsumers { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schemas.Pockets);

        modelBuilder.ApplyConfiguration(new PocketConfiguration());
        modelBuilder.ApplyConfiguration(new IdempotencyKeyConfiguration());
        modelBuilder.ApplyConfiguration(new OutboxMessageConfiguration(Schemas.Pockets));
        modelBuilder.ApplyConfiguration(new OutboxMessageConsumerConfiguration(Schemas.Pockets));
        modelBuilder.ApplyConfiguration(new InboxMessageConfiguration(Schemas.Pockets));
        modelBuilder.ApplyConfiguration(new InboxMessageConsumerConfiguration(Schemas.Pockets));

        modelBuilder.Entity<Pocket>().HasQueryFilter(e => _currentTenant.TenantId != null && e.TenantId == _currentTenant.TenantId!.Value);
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
