using Finance.Common.Application.Tenancy;
using Finance.Modules.Cash.Application.Abstractions.Data;
using Microsoft.Extensions.DependencyInjection;
using Finance.Modules.Cash.Application.RecurringRules;
using Finance.Modules.Cash.Domain.Accounts;
using Finance.Modules.Cash.Domain.Recurring;
using Finance.Modules.Cash.Domain.Transactions;

namespace Finance.Modules.Cash.Infrastructure.Recurring;

internal sealed class AccountRecurringRuleProcessor : IRecurringRuleProcessor
{
    public bool CanProcess(RecurringRule rule) => rule.IsAccountRule;

    public async Task ProcessAsync(RecurringRule rule, IServiceProvider scope, CancellationToken cancellationToken = default)
    {
        IScopedTenantContext tenantContext = scope.GetRequiredService<IScopedTenantContext>();
        tenantContext.Set(rule.TenantId);

        ILedgerPeriodRepository ledgerPeriodRepository = scope.GetRequiredService<ILedgerPeriodRepository>();
        ITransactionRepository transactionRepository = scope.GetRequiredService<ITransactionRepository>();

        Guid ledgerId = await GetLedgerIdForAccountAsync(scope, rule.TenantId, rule.AccountId!.Value, cancellationToken);
        bool periodClosed = await ledgerPeriodRepository.IsPeriodClosedAsync(
            rule.TenantId,
            ledgerId,
            rule.NextOccurrenceUtc.Year,
            rule.NextOccurrenceUtc.Month,
            cancellationToken);

        if (periodClosed)
        {
            return; // Job ainda avançará NextOccurrence para não reprocessar
        }

        var transaction = Transaction.Create(
            rule.TenantId,
            rule.AccountId!.Value,
            rule.Amount,
            rule.Description,
            rule.NextOccurrenceUtc,
            rule.CategoryId,
            rule.Notes);

        await transactionRepository.AddAsync(transaction, cancellationToken);
    }

    private static async Task<Guid> GetLedgerIdForAccountAsync(IServiceProvider sp, Guid tenantId, Guid accountId, CancellationToken ct)
    {
        IAccountRepository accountRepository = sp.GetRequiredService<IAccountRepository>();
        Account? account = await accountRepository.FindByIdAsync(tenantId, accountId, ct);
        return account?.LedgerId ?? Guid.Empty;
    }
}
