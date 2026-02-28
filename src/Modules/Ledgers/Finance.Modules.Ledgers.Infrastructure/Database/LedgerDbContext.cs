using System.Reflection;
using Finance.Common.Domain;
using Finance.Common.Infrastructure.Inbox;
using Finance.Common.Infrastructure.Outbox;
using Finance.Common.Application.Tenancy;
using Finance.Modules.Ledgers.Application.Abstractions.Data;
using Finance.Modules.Ledgers.Domain;
using Finance.Modules.Ledgers.Domain.Accounts;
using Finance.Modules.Ledgers.Domain.Advice;
using Finance.Modules.Ledgers.Domain.Alerts;
using Finance.Modules.Ledgers.Domain.Banks;
using Finance.Modules.Ledgers.Domain.Bills;
using Finance.Modules.Ledgers.Domain.Categories;
using Finance.Modules.Ledgers.Domain.CostCenters;
using Finance.Modules.Ledgers.Domain.InstallmentPlans;
using Finance.Modules.Ledgers.Domain.PlannedTransactions;
using Finance.Modules.Ledgers.Domain.TransferPlans;
using Finance.Modules.Ledgers.Domain.Transactions;
using Finance.Modules.Ledgers.Domain.Goals;
using Finance.Modules.Ledgers.Domain.Ledgers;
using Finance.Modules.Ledgers.Infrastructure.Accounts;
using Finance.Modules.Ledgers.Infrastructure.Advice;
using Finance.Modules.Ledgers.Infrastructure.Alerts;
using Finance.Modules.Ledgers.Infrastructure.Bills;
using Finance.Modules.Ledgers.Infrastructure.Categories;
using Finance.Modules.Ledgers.Infrastructure.CategoryBudgets;
using Finance.Modules.Ledgers.Infrastructure.CostCenters;
using Finance.Modules.Ledgers.Infrastructure.Goals;
using Finance.Modules.Ledgers.Infrastructure.InstallmentPlans;
using Finance.Modules.Ledgers.Infrastructure.InstallmentSettlements;
using Finance.Modules.Ledgers.Domain.LedgerPeriods;
using Finance.Modules.Ledgers.Domain.Reconciliation;
using Finance.Modules.Ledgers.Infrastructure.LedgerPeriods;
using Finance.Modules.Ledgers.Infrastructure.Reconciliation;
using Finance.Modules.Ledgers.Infrastructure.Ledgers;
using Finance.Modules.Ledgers.Infrastructure.PlannedTransactions;
using Finance.Modules.Ledgers.Infrastructure.Transactions;
using Finance.Modules.Ledgers.Infrastructure.TransferPlans;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace Finance.Modules.Ledgers.Infrastructure.Database;

public sealed class LedgerDbContext : DbContext, IUnitOfWork
{
    private readonly ICurrentTenant _currentTenant;

    public LedgerDbContext(DbContextOptions<LedgerDbContext> options, ICurrentTenant currentTenant)
        : base(options)
    {
        _currentTenant = currentTenant;
    }

    internal DbSet<Ledger> Ledgers { get; set; }

    internal DbSet<Account> Accounts { get; set; }

    internal DbSet<Bank> Banks { get; set; }

    internal DbSet<Transaction> Transactions { get; set; }

    internal DbSet<Category> Categories { get; set; }

    internal DbSet<CostCenter> CostCenters { get; set; }

    internal DbSet<InstallmentPlan> InstallmentPlans { get; set; }

    internal DbSet<InstallmentSettlement> InstallmentSettlements { get; set; }

    internal DbSet<CategoryBudget> CategoryBudgets { get; set; }

    internal DbSet<Bill> Bills { get; set; }

    internal DbSet<BillPayment> BillPayments { get; set; }

    internal DbSet<PlannedTransaction> PlannedTransactions { get; set; }

    internal DbSet<TransferPlan> TransferPlans { get; set; }

    internal DbSet<Alert> Alerts { get; set; }

    internal DbSet<AiAdviceLog> AiAdviceLogs { get; set; }

    internal DbSet<TenantAiAdviceSettings> TenantAiAdviceSettings { get; set; }

    internal DbSet<Goal> Goals { get; set; }

    internal DbSet<LedgerPeriod> LedgerPeriods { get; set; }

    internal DbSet<ReconciliationDiscrepancy> ReconciliationDiscrepancies { get; set; }

    internal DbSet<OutboxMessage> OutboxMessages { get; set; }

    internal DbSet<InboxMessage> InboxMessages { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schemas.Ledger);

        modelBuilder.ApplyConfiguration(new LedgerConfiguration());
        modelBuilder.ApplyConfiguration(new AccountConfiguration());
        modelBuilder.ApplyConfiguration(new BankConfiguration());
        modelBuilder.ApplyConfiguration(new CategoryConfiguration());
        modelBuilder.ApplyConfiguration(new CostCenterConfiguration());
        modelBuilder.ApplyConfiguration(new TransactionConfiguration());
        modelBuilder.ApplyConfiguration(new InstallmentPlanConfiguration());
        modelBuilder.ApplyConfiguration(new InstallmentSettlementConfiguration());
        modelBuilder.ApplyConfiguration(new CategoryBudgetConfiguration());
        modelBuilder.ApplyConfiguration(new BillConfiguration());
        modelBuilder.ApplyConfiguration(new BillPaymentConfiguration());
        modelBuilder.ApplyConfiguration(new PlannedTransactionConfiguration());
        modelBuilder.ApplyConfiguration(new TransferPlanConfiguration());
        modelBuilder.ApplyConfiguration(new AlertConfiguration());
        modelBuilder.ApplyConfiguration(new AiAdviceLogConfiguration());
        modelBuilder.ApplyConfiguration(new TenantAiAdviceSettingsConfiguration());
        modelBuilder.ApplyConfiguration(new GoalConfiguration());
        modelBuilder.ApplyConfiguration(new LedgerPeriodConfiguration());
        modelBuilder.ApplyConfiguration(new ReconciliationDiscrepancyConfiguration());
        modelBuilder.ApplyConfiguration(new OutboxMessageConfiguration(Schemas.Ledger));
        modelBuilder.ApplyConfiguration(new OutboxMessageConsumerConfiguration(Schemas.Ledger));
        modelBuilder.ApplyConfiguration(new InboxMessageConfiguration(Schemas.Ledger));
        modelBuilder.ApplyConfiguration(new InboxMessageConsumerConfiguration(Schemas.Ledger));

        ApplyTenantQueryFilters(modelBuilder);
    }

    private void ApplyTenantQueryFilters(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Ledger>().HasQueryFilter(e => _currentTenant.TenantId != null && e.TenantId == _currentTenant.TenantId!.Value);
        modelBuilder.Entity<Account>().HasQueryFilter(e => _currentTenant.TenantId != null && e.TenantId == _currentTenant.TenantId!.Value);
        modelBuilder.Entity<Transaction>().HasQueryFilter(e => _currentTenant.TenantId != null && e.TenantId == _currentTenant.TenantId!.Value);
        modelBuilder.Entity<Category>().HasQueryFilter(e => _currentTenant.TenantId != null && e.TenantId == _currentTenant.TenantId!.Value);
        modelBuilder.Entity<CostCenter>().HasQueryFilter(e => _currentTenant.TenantId != null && e.TenantId == _currentTenant.TenantId!.Value);
        modelBuilder.Entity<InstallmentPlan>().HasQueryFilter(e => _currentTenant.TenantId != null && e.TenantId == _currentTenant.TenantId!.Value);
        modelBuilder.Entity<CategoryBudget>().HasQueryFilter(e => _currentTenant.TenantId != null && e.TenantId == _currentTenant.TenantId!.Value);
        modelBuilder.Entity<Bill>().HasQueryFilter(e => _currentTenant.TenantId != null && e.TenantId == _currentTenant.TenantId!.Value);
        modelBuilder.Entity<BillPayment>().HasQueryFilter(e => _currentTenant.TenantId != null && e.TenantId == _currentTenant.TenantId!.Value);
        modelBuilder.Entity<PlannedTransaction>().HasQueryFilter(e => _currentTenant.TenantId != null && e.TenantId == _currentTenant.TenantId!.Value);
        modelBuilder.Entity<TransferPlan>().HasQueryFilter(e => _currentTenant.TenantId != null && e.TenantId == _currentTenant.TenantId!.Value);
        modelBuilder.Entity<Alert>().HasQueryFilter(e => _currentTenant.TenantId != null && e.TenantId == _currentTenant.TenantId!.Value);
        modelBuilder.Entity<AiAdviceLog>().HasQueryFilter(e => _currentTenant.TenantId != null && e.TenantId == _currentTenant.TenantId!.Value);
        modelBuilder.Entity<TenantAiAdviceSettings>().HasQueryFilter(e => _currentTenant.TenantId != null && e.TenantId == _currentTenant.TenantId!.Value);
        modelBuilder.Entity<Goal>().HasQueryFilter(e => _currentTenant.TenantId != null && e.TenantId == _currentTenant.TenantId!.Value);
        modelBuilder.Entity<LedgerPeriod>().HasQueryFilter(e => _currentTenant.TenantId != null && e.TenantId == _currentTenant.TenantId!.Value);
        modelBuilder.Entity<ReconciliationDiscrepancy>().HasQueryFilter(e => _currentTenant.TenantId != null && e.TenantId == _currentTenant.TenantId!.Value);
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
