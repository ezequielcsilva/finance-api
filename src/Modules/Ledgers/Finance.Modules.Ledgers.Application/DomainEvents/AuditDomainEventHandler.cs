using Finance.Common.Application.EventLog;
using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Ledgers.Domain;
using Finance.Modules.Ledgers.Domain.Goals;
using Finance.Modules.Ledgers.Domain.Ledgers;
using Finance.Modules.Ledgers.Domain.Accounts;
using Finance.Modules.Ledgers.Domain.Bills;
using Finance.Modules.Ledgers.Domain.Transactions;
using Finance.Modules.Ledgers.Domain.TransferPlans;

namespace Finance.Modules.Ledgers.Application.DomainEvents;

internal sealed class AuditDomainEventHandler(IEventLogWriter eventLogWriter, IScopedTenantContext scopedTenantContext)
    : IDomainEventHandler<TransactionCreatedDomainEvent>,
        IDomainEventHandler<TransactionDeletedDomainEvent>,
        IDomainEventHandler<BillCreatedDomainEvent>,
        IDomainEventHandler<BillUpdatedDomainEvent>,
        IDomainEventHandler<BillDeletedDomainEvent>,
        IDomainEventHandler<AccountUpdatedDomainEvent>,
        IDomainEventHandler<AccountDeletedDomainEvent>,
        IDomainEventHandler<LedgerUpdatedDomainEvent>,
        IDomainEventHandler<LedgerDeletedDomainEvent>,
        IDomainEventHandler<TransferPlanUpdatedDomainEvent>,
        IDomainEventHandler<TransferPlanDeletedDomainEvent>,
        IDomainEventHandler<GoalDeletedDomainEvent>
{
    public Task Handle(IDomainEvent domainEvent, CancellationToken cancellationToken = default) =>
        domainEvent switch
        {
            TransactionCreatedDomainEvent e => Handle(e, cancellationToken),
            TransactionDeletedDomainEvent e => Handle(e, cancellationToken),
            BillCreatedDomainEvent e => Handle(e, cancellationToken),
            BillUpdatedDomainEvent e => Handle(e, cancellationToken),
            BillDeletedDomainEvent e => Handle(e, cancellationToken),
            AccountUpdatedDomainEvent e => Handle(e, cancellationToken),
            AccountDeletedDomainEvent e => Handle(e, cancellationToken),
            LedgerUpdatedDomainEvent e => Handle(e, cancellationToken),
            LedgerDeletedDomainEvent e => Handle(e, cancellationToken),
            TransferPlanUpdatedDomainEvent e => Handle(e, cancellationToken),
            TransferPlanDeletedDomainEvent e => Handle(e, cancellationToken),
            GoalDeletedDomainEvent e => Handle(e, cancellationToken),
            _ => Task.CompletedTask
        };

    public Task Handle(TransactionCreatedDomainEvent e, CancellationToken cancellationToken = default) => AppendAsync(
        e.TenantId,
        e.InitiatorUserId,
        e.TransferGroupId.HasValue ? "ledger.transfer.created" : "ledger.transaction.created",
        e.TransferGroupId.HasValue ? "Transfer" : "Transaction",
        e.TransferGroupId ?? e.TransactionId,
        new
        {
            transactionId = e.TransactionId,
            accountId = e.AccountId,
            amount = e.Amount,
            occurredAtUtc = e.OccurredAtUtc,
            transferGroupId = e.TransferGroupId,
            transferKind = e.TransferKind
        },
        cancellationToken);

    public Task Handle(TransactionDeletedDomainEvent e, CancellationToken cancellationToken = default) => AppendAsync(
        e.TenantId,
        e.InitiatorUserId,
        "ledger.transaction.deleted",
        "Transaction",
        e.TransactionId,
        new { transactionId = e.TransactionId, amount = e.Amount, accountId = e.AccountId },
        cancellationToken);

    public Task Handle(BillCreatedDomainEvent e, CancellationToken cancellationToken = default) => AppendAsync(
        e.TenantId,
        e.InitiatorUserId,
        "ledger.bill.created",
        "Bill",
        e.BillId,
        new { billId = e.BillId, amount = e.Amount },
        cancellationToken);

    public Task Handle(BillUpdatedDomainEvent e, CancellationToken cancellationToken = default) => AppendAsync(
        e.TenantId,
        e.InitiatorUserId,
        "ledger.bill.updated",
        "Bill",
        e.BillId,
        new { billId = e.BillId, amount = e.Amount },
        cancellationToken);

    public Task Handle(BillDeletedDomainEvent e, CancellationToken cancellationToken = default) => AppendAsync(
        e.TenantId,
        e.InitiatorUserId,
        "ledger.bill.deleted",
        "Bill",
        e.BillId,
        new { billId = e.BillId, amount = e.Amount },
        cancellationToken);

    public Task Handle(AccountUpdatedDomainEvent e, CancellationToken cancellationToken = default) => AppendAsync(
        e.TenantId,
        e.InitiatorUserId,
        "ledger.account.updated",
        "Account",
        e.AccountId,
        new { accountId = e.AccountId, name = e.Name },
        cancellationToken);

    public Task Handle(AccountDeletedDomainEvent e, CancellationToken cancellationToken = default) => AppendAsync(
        e.TenantId,
        e.InitiatorUserId,
        "ledger.account.deleted",
        "Account",
        e.AccountId,
        new { accountId = e.AccountId, name = e.Name },
        cancellationToken);

    public Task Handle(LedgerUpdatedDomainEvent e, CancellationToken cancellationToken = default) => AppendAsync(
        e.TenantId,
        e.InitiatorUserId,
        "ledger.ledger.updated",
        "Ledger",
        e.LedgerId,
        new { ledgerId = e.LedgerId, name = e.Name },
        cancellationToken);

    public Task Handle(LedgerDeletedDomainEvent e, CancellationToken cancellationToken = default) => AppendAsync(
        e.TenantId,
        e.InitiatorUserId,
        "ledger.ledger.deleted",
        "Ledger",
        e.LedgerId,
        new { ledgerId = e.LedgerId, name = e.Name },
        cancellationToken);

    public Task Handle(TransferPlanUpdatedDomainEvent e, CancellationToken cancellationToken = default) => AppendAsync(
        e.TenantId,
        e.InitiatorUserId,
        "ledger.transfer-plan.updated",
        "TransferPlan",
        e.TransferPlanId,
        new { transferPlanId = e.TransferPlanId },
        cancellationToken);

    public Task Handle(TransferPlanDeletedDomainEvent e, CancellationToken cancellationToken = default) => AppendAsync(
        e.TenantId,
        e.InitiatorUserId,
        "ledger.transfer-plan.deleted",
        "TransferPlan",
        e.TransferPlanId,
        new { transferPlanId = e.TransferPlanId },
        cancellationToken);

    public Task Handle(GoalDeletedDomainEvent e, CancellationToken cancellationToken = default) => AppendAsync(
        e.TenantId,
        e.InitiatorUserId,
        "ledger.goal.deleted",
        "Goal",
        e.GoalId,
        new { goalId = e.GoalId, targetAmount = e.TargetAmount },
        cancellationToken);

    private async Task AppendAsync(
        Guid tenantId,
        Guid? initiatorUserId,
        string eventType,
        string aggregateType,
        Guid aggregateId,
        object data,
        CancellationToken cancellationToken = default)
    {
        scopedTenantContext.Set(tenantId);
        await eventLogWriter.AppendAsync(new EventLogEntry
        {
            TenantId = tenantId,
            OccurredAtUtc = DateTimeOffset.UtcNow,
            EventType = eventType,
            AggregateType = aggregateType,
            AggregateId = aggregateId,
            ActorUserId = initiatorUserId?.ToString(),
            Severity = "Info",
            Data = data
        }, cancellationToken);
    }
}
