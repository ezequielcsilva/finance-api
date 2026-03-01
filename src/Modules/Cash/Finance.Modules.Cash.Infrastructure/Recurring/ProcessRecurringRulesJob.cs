using Finance.Common.Application.Clock;
using Finance.Common.Application.Tenancy;
using Finance.Modules.Cash.Application.Abstractions.Data;
using Finance.Modules.Cash.Application.RecurringRules;
using Finance.Modules.Cash.Domain.Transactions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Quartz;

namespace Finance.Modules.Cash.Infrastructure.Recurring;

[DisallowConcurrentExecution]
internal sealed class ProcessRecurringRulesJob(
    IServiceScopeFactory serviceScopeFactory,
    IDateTimeProvider dateTimeProvider,
    ILogger<ProcessRecurringRulesJob> logger) : IJob
{
    public async Task Execute(IJobExecutionContext context)
    {
        logger.LogInformation("Cash - Beginning to process recurring rules");

        DateTime now = dateTimeProvider.UtcNow;

        using IServiceScope scope = serviceScopeFactory.CreateScope();
        IRecurringRuleRepository repository = scope.ServiceProvider.GetRequiredService<IRecurringRuleRepository>();
        IReadOnlyList<Domain.Recurring.RecurringRule> dueRules = await repository.GetDueRulesAsync(now, context.CancellationToken);

        if (dueRules.Count == 0)
        {
            logger.LogDebug("Cash - No recurring rules due");
            return;
        }

        IUnitOfWork unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
        ITransactionRepository transactionRepository = scope.ServiceProvider.GetRequiredService<ITransactionRepository>();
        ILedgerPeriodRepository ledgerPeriodRepository = scope.ServiceProvider.GetRequiredService<ILedgerPeriodRepository>();
        IScopedTenantContext tenantContext = scope.ServiceProvider.GetRequiredService<IScopedTenantContext>();

        int processed = 0;
        foreach (Domain.Recurring.RecurringRule rule in dueRules)
        {
            try
            {
                tenantContext.Set(rule.TenantId);

                Guid ledgerId = await GetLedgerIdForAccountAsync(scope.ServiceProvider, rule.TenantId, rule.AccountId, context.CancellationToken);
                bool periodClosed = await ledgerPeriodRepository.IsPeriodClosedAsync(
                    rule.TenantId,
                    ledgerId,
                    rule.NextOccurrenceUtc.Year,
                    rule.NextOccurrenceUtc.Month,
                    context.CancellationToken);

                if (periodClosed)
                {
                    logger.LogWarning("Recurring rule {RuleId} skipped: period {Year}-{Month} is closed",
                        rule.Id, rule.NextOccurrenceUtc.Year, rule.NextOccurrenceUtc.Month);
                    rule.AdvanceNextOccurrence();
                    await unitOfWork.SaveChangesAsync(context.CancellationToken);
                    continue;
                }

                var transaction = Transaction.Create(
                    rule.TenantId,
                    rule.AccountId,
                    rule.Amount,
                    rule.Description,
                    rule.NextOccurrenceUtc,
                    rule.CategoryId,
                    rule.Notes);

                await transactionRepository.AddAsync(transaction, context.CancellationToken);
                rule.AdvanceNextOccurrence();
                await unitOfWork.SaveChangesAsync(context.CancellationToken);
                processed++;
            }
            catch (Exception ex)
            {
                if (logger.IsEnabled(LogLevel.Error))
                {
                    logger.LogError(ex, "Cash - Failed to process recurring rule {RuleId} for tenant {TenantId}",
                        rule.Id, rule.TenantId);
                }
            }
        }

        if (logger.IsEnabled(LogLevel.Information))
        {
            logger.LogInformation("Cash - Completed processing recurring rules ({Processed} processed)", processed);
        }
    }

    private static async Task<Guid> GetLedgerIdForAccountAsync(IServiceProvider sp, Guid tenantId, Guid accountId, CancellationToken ct)
    {
        IAccountRepository accountRepository = sp.GetRequiredService<IAccountRepository>();
        Domain.Accounts.Account? account = await accountRepository.FindByIdAsync(tenantId, accountId, ct);
        return account?.LedgerId ?? Guid.Empty;
    }
}
