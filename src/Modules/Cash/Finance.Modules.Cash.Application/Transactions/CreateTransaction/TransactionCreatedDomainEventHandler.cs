using Finance.Common.Application.EventBus;
using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Cash.Application.Abstractions.Data;
using Finance.Modules.Cash.Domain.Accounts;
using Finance.Modules.Cash.Domain.Ledgers;
using Finance.Modules.Cash.Domain.Transactions;
using Finance.Modules.Cash.IntegrationEvents;

namespace Finance.Modules.Cash.Application.Transactions.CreateTransaction;

internal sealed class TransactionCreatedDomainEventHandler(
    IEventBus eventBus,
    IAccountRepository accountRepository,
    ILedgerRepository ledgerRepository,
    IScopedTenantContext scopedTenantContext) : IDomainEventHandler<TransactionCreatedDomainEvent>
{
    public Task Handle(IDomainEvent domainEvent, CancellationToken cancellationToken = default) =>
        Handle((TransactionCreatedDomainEvent)domainEvent, cancellationToken);

    public async Task Handle(TransactionCreatedDomainEvent domainEvent, CancellationToken cancellationToken = default)
    {
        scopedTenantContext.Set(domainEvent.TenantId);
        Account? account = await accountRepository.FindByIdAsync(domainEvent.TenantId, domainEvent.AccountId, cancellationToken);
        Ledger? ledger = account is not null
            ? await ledgerRepository.FindByIdAsync(domainEvent.TenantId, account.LedgerId, cancellationToken)            : null;
        Guid ledgerId = account?.LedgerId ?? Guid.Empty;
        string ledgerName = ledger?.Name ?? string.Empty;
        int ledgerType = ledger is not null ? (int)ledger.Type : 0;

        var integrationEvent = new TransactionCreatedIntegrationEvent(
            domainEvent.TenantId,
            domainEvent.TransactionId,
            domainEvent.AccountId,
            ledgerId,
            ledgerName,
            ledgerType,
            domainEvent.Amount,
            domainEvent.OccurredAtUtc);

        await eventBus.PublishAsync(integrationEvent, cancellationToken);
    }
}
