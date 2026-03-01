using System.Reflection;
using Finance.Common.Application.Tenancy;
using Finance.Modules.Cash.Application.Abstractions.Data;
using Finance.Common.Domain;
using Finance.Common.Infrastructure.Inbox;
using Finance.Common.Infrastructure.Outbox;
using Finance.Modules.Cash.Domain.Accounts;
using Finance.Modules.Cash.Domain.Banks;
using Finance.Modules.Cash.Domain.Ledgers;
using Finance.Modules.Cash.Domain.LedgerPeriods;
using Finance.Modules.Cash.Domain.Recurring;
using Finance.Modules.Cash.Domain.Transactions;
using Finance.Modules.Cash.Infrastructure.Accounts;
using Finance.Modules.Cash.Infrastructure.Banks;
using Finance.Modules.Cash.Infrastructure.LedgerPeriods;
using Finance.Modules.Cash.Infrastructure.Ledgers;
using Finance.Modules.Cash.Infrastructure.Recurring;
using Finance.Modules.Cash.Infrastructure.Transactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace Finance.Modules.Cash.Infrastructure.Database;

public sealed class CashDbContext : DbContext, IUnitOfWork
{
    private readonly ICurrentTenant _currentTenant;

    public CashDbContext(DbContextOptions<CashDbContext> options, ICurrentTenant currentTenant)
        : base(options)
    {
        _currentTenant = currentTenant;
    }

    internal DbSet<Ledger> Ledgers { get; set; }

    internal DbSet<Account> Accounts { get; set; }

    internal DbSet<Bank> Banks { get; set; }

    internal DbSet<Transaction> Transactions { get; set; }

    internal DbSet<TransactionTag> TransactionTags { get; set; }

    internal DbSet<LedgerPeriod> LedgerPeriods { get; set; }

    internal DbSet<RecurringRule> RecurringRules { get; set; }

    internal DbSet<OutboxMessage> OutboxMessages { get; set; }

    internal DbSet<InboxMessage> InboxMessages { get; set; }

    internal DbSet<OutboxMessageConsumer> OutboxMessageConsumers { get; set; }

    internal DbSet<InboxMessageConsumer> InboxMessageConsumers { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schemas.Cash);

        modelBuilder.ApplyConfiguration(new LedgerConfiguration());
        modelBuilder.ApplyConfiguration(new AccountConfiguration());
        modelBuilder.ApplyConfiguration(new BankConfiguration());
        modelBuilder.ApplyConfiguration(new TransactionConfiguration());
        modelBuilder.ApplyConfiguration(new TransactionTagConfiguration());
        modelBuilder.ApplyConfiguration(new LedgerPeriodConfiguration());
        modelBuilder.ApplyConfiguration(new RecurringRuleConfiguration());
        modelBuilder.ApplyConfiguration(new OutboxMessageConfiguration(Schemas.Cash));
        modelBuilder.ApplyConfiguration(new OutboxMessageConsumerConfiguration(Schemas.Cash));
        modelBuilder.ApplyConfiguration(new InboxMessageConfiguration(Schemas.Cash));
        modelBuilder.ApplyConfiguration(new InboxMessageConsumerConfiguration(Schemas.Cash));

        ApplyTenantQueryFilters(modelBuilder);
    }

    private void ApplyTenantQueryFilters(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Ledger>().HasQueryFilter(e => _currentTenant.TenantId != null && e.TenantId == _currentTenant.TenantId!.Value);
        modelBuilder.Entity<Account>().HasQueryFilter(e => _currentTenant.TenantId != null && e.TenantId == _currentTenant.TenantId!.Value);
        modelBuilder.Entity<Transaction>().HasQueryFilter(e => _currentTenant.TenantId != null && e.TenantId == _currentTenant.TenantId!.Value);
        modelBuilder.Entity<LedgerPeriod>().HasQueryFilter(e => _currentTenant.TenantId != null && e.TenantId == _currentTenant.TenantId!.Value);
        modelBuilder.Entity<RecurringRule>().HasQueryFilter(e => _currentTenant.TenantId != null && e.TenantId == _currentTenant.TenantId!.Value);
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
