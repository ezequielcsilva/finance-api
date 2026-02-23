using Finance.Common.Application.EventLog;
using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Ledgers.Domain;
using Finance.Modules.Ledgers.Domain.Accounts;
using Finance.Modules.Ledgers.Domain.Bills;
using Finance.Modules.Ledgers.Domain.Goals;
using Finance.Modules.Ledgers.Domain.Ledgers;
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
        e.Transaction.TenantId,
        e.InitiatorUserId,
        e.Transaction.TransferGroupId.HasValue ? "ledger.transfer.created" : "ledger.transaction.created",
        e.Transaction.TransferGroupId.HasValue ? "Transfer" : "Transaction",
        e.Transaction.TransferGroupId ?? e.Transaction.Id,
        new
        {
            transactionId = e.Transaction.Id,
            accountId = e.Transaction.AccountId,
            amount = e.Transaction.Amount,
            occurredAtUtc = e.Transaction.OccurredAtUtc,
            transferGroupId = e.Transaction.TransferGroupId,
            transferKind = e.Transaction.TransferKind
        },
        cancellationToken);

    public Task Handle(TransactionDeletedDomainEvent e, CancellationToken cancellationToken = default) => AppendAsync(
        e.Transaction.TenantId,
        e.InitiatorUserId,
        "ledger.transaction.deleted",
        "Transaction",
        e.Transaction.Id,
        new { transactionId = e.Transaction.Id, amount = e.Transaction.Amount, accountId = e.Transaction.AccountId },
        cancellationToken);

    public Task Handle(BillCreatedDomainEvent e, CancellationToken cancellationToken = default) => AppendAsync(
        e.Bill.TenantId,
        e.InitiatorUserId,
        "ledger.bill.created",
        "Bill",
        e.Bill.Id,
        new { billId = e.Bill.Id, amount = e.Bill.Amount },
        cancellationToken);

    public Task Handle(BillUpdatedDomainEvent e, CancellationToken cancellationToken = default) => AppendAsync(
        e.Bill.TenantId,
        e.InitiatorUserId,
        "ledger.bill.updated",
        "Bill",
        e.Bill.Id,
        new { billId = e.Bill.Id, amount = e.Bill.Amount },
        cancellationToken);

    public Task Handle(BillDeletedDomainEvent e, CancellationToken cancellationToken = default) => AppendAsync(
        e.Bill.TenantId,
        e.InitiatorUserId,
        "ledger.bill.deleted",
        "Bill",
        e.Bill.Id,
        new { billId = e.Bill.Id, amount = e.Bill.Amount },
        cancellationToken);

    public Task Handle(AccountUpdatedDomainEvent e, CancellationToken cancellationToken = default) => AppendAsync(
        e.Account.TenantId,
        e.InitiatorUserId,
        "ledger.account.updated",
        "Account",
        e.Account.Id,
        new { accountId = e.Account.Id, name = e.Account.Name },
        cancellationToken);

    public Task Handle(AccountDeletedDomainEvent e, CancellationToken cancellationToken = default) => AppendAsync(
        e.Account.TenantId,
        e.InitiatorUserId,
        "ledger.account.deleted",
        "Account",
        e.Account.Id,
        new { accountId = e.Account.Id, name = e.Account.Name },
        cancellationToken);

    public Task Handle(LedgerUpdatedDomainEvent e, CancellationToken cancellationToken = default) => AppendAsync(
        e.Ledger.TenantId,
        e.InitiatorUserId,
        "ledger.ledger.updated",
        "Ledger",
        e.Ledger.Id,
        new { ledgerId = e.Ledger.Id, name = e.Ledger.Name },
        cancellationToken);

    public Task Handle(LedgerDeletedDomainEvent e, CancellationToken cancellationToken = default) => AppendAsync(
        e.Ledger.TenantId,
        e.InitiatorUserId,
        "ledger.ledger.deleted",
        "Ledger",
        e.Ledger.Id,
        new { ledgerId = e.Ledger.Id, name = e.Ledger.Name },
        cancellationToken);

    public Task Handle(TransferPlanUpdatedDomainEvent e, CancellationToken cancellationToken = default) => AppendAsync(
        e.TransferPlan.TenantId,
        e.InitiatorUserId,
        "ledger.transfer-plan.updated",
        "TransferPlan",
        e.TransferPlan.Id,
        new { transferPlanId = e.TransferPlan.Id },
        cancellationToken);

    public Task Handle(TransferPlanDeletedDomainEvent e, CancellationToken cancellationToken = default) => AppendAsync(
        e.TransferPlan.TenantId,
        e.InitiatorUserId,
        "ledger.transfer-plan.deleted",
        "TransferPlan",
        e.TransferPlan.Id,
        new { transferPlanId = e.TransferPlan.Id },
        cancellationToken);

    public Task Handle(GoalDeletedDomainEvent e, CancellationToken cancellationToken = default) => AppendAsync(
        e.Goal.TenantId,
        e.InitiatorUserId,
        "ledger.goal.deleted",
        "Goal",
        e.Goal.Id,
        new { goalId = e.Goal.Id, targetAmount = e.Goal.TargetAmount },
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
