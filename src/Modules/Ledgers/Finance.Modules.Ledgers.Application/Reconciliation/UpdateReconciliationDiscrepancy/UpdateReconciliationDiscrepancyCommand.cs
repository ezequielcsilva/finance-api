using Finance.Common.Application.Messaging;
using Finance.Modules.Ledgers.Domain.Reconciliation;

namespace Finance.Modules.Ledgers.Application.Reconciliation.UpdateReconciliationDiscrepancy;

public sealed record UpdateReconciliationDiscrepancyCommand(Guid Id, ReconciliationDiscrepancyStatus Status) : ICommand;
