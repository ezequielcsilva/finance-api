using Finance.Common.Application.EventBus;
using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Ledgers.Application.Accounts.CreateAccount;
using Finance.Modules.Ledgers.Application.Ledgers.CreateLedger;
using Finance.Modules.Ledgers.Domain.Ledgers;
using Finance.Modules.Ledgers.Domain.Transactions;
using Finance.Modules.Ledgers.IntegrationEvents;

namespace Finance.Modules.Ledgers.Application.DomainEvents;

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
        Account? account = await accountRepository.FindByIdAsync(domainEvent.TenantId, domainEvent.AccountId, cancellationToken).ConfigureAwait(false);
        Ledger? ledger = account is not null
            ? await ledgerRepository.FindByIdAsync(domainEvent.TenantId, account.LedgerId, cancellationToken).ConfigureAwait(false)
            : null;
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

        await eventBus.PublishAsync(integrationEvent, cancellationToken).ConfigureAwait(false);
    }
}
