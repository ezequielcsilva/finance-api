# Inventário - Refatoração Vertical Slice (Evently)

## Ledgers.Domain - Arquivos no root → pastas de feature

| Arquivo | Destino | Namespace target |
|---------|---------|------------------|
| Bill.cs | Bills/ | Finance.Modules.Ledgers.Domain.Bills |
| BillPayment.cs | Bills/ | Finance.Modules.Ledgers.Domain.Bills |
| BillFrequency.cs | Bills/ | Finance.Modules.Ledgers.Domain.Bills |
| Goal.cs | Goals/ | Finance.Modules.Ledgers.Domain.Goals |
| Ledger.cs | Ledgers/ | Finance.Modules.Ledgers.Domain.Ledgers |
| LedgerType.cs | Ledgers/ | Finance.Modules.Ledgers.Domain.Ledgers |
| Transaction.cs | Transactions/ | Finance.Modules.Ledgers.Domain.Transactions |
| TransferPlan.cs | TransferPlans/ | Finance.Modules.Ledgers.Domain.TransferPlans |
| TransferPlanAmountType.cs | TransferPlans/ | Finance.Modules.Ledgers.Domain.TransferPlans |
| TransferPlanRuleType.cs | TransferPlans/ | Finance.Modules.Ledgers.Domain.TransferPlans |
| PlannedTransaction.cs | PlannedTransactions/ | Finance.Modules.Ledgers.Domain.PlannedTransactions |
| PlannedTransactionStatus.cs | PlannedTransactions/ | Finance.Modules.Ledgers.Domain.PlannedTransactions |
| PlannedTransactionSourceType.cs | PlannedTransactions/ | Finance.Modules.Ledgers.Domain.PlannedTransactions |
| InstallmentPlan.cs | InstallmentPlans/ | Finance.Modules.Ledgers.Domain.InstallmentPlans |
| InstallmentPlanKind.cs | InstallmentPlans/ | Finance.Modules.Ledgers.Domain.InstallmentPlans |
| InstallmentSettlement.cs | InstallmentPlans/ | Finance.Modules.Ledgers.Domain.InstallmentPlans |
| Category.cs | Categories/ | Finance.Modules.Ledgers.Domain.Categories |
| CategoryType.cs | Categories/ | Finance.Modules.Ledgers.Domain.Categories |
| CategoryBudget.cs | Categories/ | Finance.Modules.Ledgers.Domain.Categories |
| DefaultCategories.cs | Categories/ | Finance.Modules.Ledgers.Domain.Categories |
| Bank.cs | root (compartilhado) | Finance.Modules.Ledgers.Domain |
| Alert.cs | root | Finance.Modules.Ledgers.Domain |
| AiAdviceLog.cs | root | Finance.Modules.Ledgers.Domain |
| TenantAiAdviceSettings.cs | root | Finance.Modules.Ledgers.Domain |
| TransferKind.cs | root | Finance.Modules.Ledgers.Domain |
| SettlementKind.cs | root | Finance.Modules.Ledgers.Domain |

## Domain Events - Entidades → IDs/value types

| Evento | Payload atual | Payload novo |
|--------|---------------|--------------|
| BillCreatedDomainEvent | (Bill Bill, Guid? InitiatorUserId) | (Guid TenantId, Guid BillId, Guid LedgerId, decimal Amount, int DueDay, string Frequency, Guid? InitiatorUserId) |
| BillUpdatedDomainEvent | (Bill Bill, Guid? InitiatorUserId) | (Guid TenantId, Guid BillId, decimal Amount, Guid? InitiatorUserId) |
| BillDeletedDomainEvent | (Bill Bill, Guid? InitiatorUserId) | (Guid TenantId, Guid BillId, decimal Amount, Guid? InitiatorUserId) |
| LedgerCreatedDomainEvent | (Ledger Ledger) | (Guid TenantId, Guid LedgerId, string Name, LedgerType Type) |
| LedgerUpdatedDomainEvent | (Ledger Ledger, Guid? InitiatorUserId) | (Guid TenantId, Guid LedgerId, string Name, Guid? InitiatorUserId) |
| LedgerDeletedDomainEvent | (Ledger Ledger, Guid? InitiatorUserId) | (Guid TenantId, Guid LedgerId, string Name, Guid? InitiatorUserId) |
| AccountUpdatedDomainEvent | (Account Account, Guid? InitiatorUserId) | (Guid TenantId, Guid AccountId, string Name, Guid? InitiatorUserId) |
| AccountDeletedDomainEvent | (Account Account, Guid? InitiatorUserId) | (Guid TenantId, Guid AccountId, string Name, Guid? InitiatorUserId) |
| TransactionCreatedDomainEvent | (Transaction Transaction, Guid? InitiatorUserId) | (Guid TenantId, Guid TransactionId, Guid AccountId, decimal Amount, DateTime OccurredAtUtc, Guid? TransferGroupId, TransferKind TransferKind, Guid? InitiatorUserId) |
| TransactionDeletedDomainEvent | (Transaction Transaction, Guid? InitiatorUserId) | (Guid TenantId, Guid TransactionId, decimal Amount, Guid AccountId, Guid? InitiatorUserId) |
| TransferPlanUpdatedDomainEvent | (TransferPlan TransferPlan, Guid? InitiatorUserId) | (Guid TenantId, Guid TransferPlanId, Guid? InitiatorUserId) |
| TransferPlanDeletedDomainEvent | (TransferPlan TransferPlan, Guid? InitiatorUserId) | (Guid TenantId, Guid TransferPlanId, Guid? InitiatorUserId) |
| GoalDeletedDomainEvent | (Goal Goal, Guid? InitiatorUserId) | (Guid TenantId, Guid GoalId, decimal? TargetAmount, Guid? InitiatorUserId) |

## Já OK (IDs apenas)
- PlannedTransactionScheduledDomainEvent
- InstallmentPlanCreatedDomainEvent
- InstallmentPlanUpdatedDomainEvent
- TenantCreatedDomainEvent
- SubscriptionPlanUpgradedDomainEvent (Plan é enum)
