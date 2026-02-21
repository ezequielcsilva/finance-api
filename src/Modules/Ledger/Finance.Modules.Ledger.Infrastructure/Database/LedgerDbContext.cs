using Finance.Common.Domain;
using Finance.Common.Infrastructure.Inbox;
using Finance.Common.Infrastructure.Outbox;
using Finance.Common.Infrastructure.Tenancy;
using Finance.Modules.Ledger.Application.Abstractions.Data;
using Finance.Modules.Ledger.Domain;
using Finance.Modules.Ledger.Infrastructure.Accounts;
using Finance.Modules.Ledger.Infrastructure.Advice;
using Finance.Modules.Ledger.Infrastructure.Alerts;
using Finance.Modules.Ledger.Infrastructure.Bills;
using Finance.Modules.Ledger.Infrastructure.Goals;
using Finance.Modules.Ledger.Infrastructure.Categories;
using Finance.Modules.Ledger.Infrastructure.CategoryBudgets;
using Finance.Modules.Ledger.Infrastructure.InstallmentPlans;
using Finance.Modules.Ledger.Infrastructure.InstallmentSettlements;
using Finance.Modules.Ledger.Infrastructure.Ledgers;
using Finance.Modules.Ledger.Infrastructure.PlannedTransactions;
using Finance.Modules.Ledger.Infrastructure.TransferPlans;
using Finance.Modules.Ledger.Infrastructure.Transactions;
using Microsoft.EntityFrameworkCore;

namespace Finance.Modules.Ledger.Infrastructure.Database;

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

    internal DbSet<Transaction> Transactions { get; set; }

    internal DbSet<Category> Categories { get; set; }

    internal DbSet<InstallmentPlan> InstallmentPlans { get; set; }

    internal DbSet<InstallmentSettlement> InstallmentSettlements { get; set; }

    internal DbSet<CategoryBudget> CategoryBudgets { get; set; }

    internal DbSet<Bill> Bills { get; set; }

    internal DbSet<PlannedTransaction> PlannedTransactions { get; set; }

    internal DbSet<TransferPlan> TransferPlans { get; set; }

    internal DbSet<Alert> Alerts { get; set; }

    internal DbSet<AiAdviceLog> AiAdviceLogs { get; set; }

    internal DbSet<TenantAiAdviceSettings> TenantAiAdviceSettings { get; set; }

    internal DbSet<Goal> Goals { get; set; }

    internal DbSet<OutboxMessage> OutboxMessages { get; set; }

    internal DbSet<InboxMessage> InboxMessages { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schemas.Ledger);

        modelBuilder.ApplyConfiguration(new LedgerConfiguration());
        modelBuilder.ApplyConfiguration(new AccountConfiguration());
        modelBuilder.ApplyConfiguration(new CategoryConfiguration());
        modelBuilder.ApplyConfiguration(new TransactionConfiguration());
        modelBuilder.ApplyConfiguration(new InstallmentPlanConfiguration());
        modelBuilder.ApplyConfiguration(new InstallmentSettlementConfiguration());
        modelBuilder.ApplyConfiguration(new CategoryBudgetConfiguration());
        modelBuilder.ApplyConfiguration(new BillConfiguration());
        modelBuilder.ApplyConfiguration(new PlannedTransactionConfiguration());
        modelBuilder.ApplyConfiguration(new TransferPlanConfiguration());
        modelBuilder.ApplyConfiguration(new AlertConfiguration());
        modelBuilder.ApplyConfiguration(new AiAdviceLogConfiguration());
        modelBuilder.ApplyConfiguration(new TenantAiAdviceSettingsConfiguration());
        modelBuilder.ApplyConfiguration(new GoalConfiguration());
        modelBuilder.ApplyConfiguration(new OutboxMessageConfiguration(Schemas.Ledger));
        modelBuilder.ApplyConfiguration(new InboxMessageConfiguration(Schemas.Ledger));
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var tenantId = _currentTenant.TenantId;

        if (tenantId.HasValue)
        {
            foreach (var entry in ChangeTracker.Entries<ITenantEntity>())
            {
                if (entry.State == EntityState.Added)
                {
                    var tenantIdProperty = entry.Entity.GetType().GetProperty("TenantId");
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
