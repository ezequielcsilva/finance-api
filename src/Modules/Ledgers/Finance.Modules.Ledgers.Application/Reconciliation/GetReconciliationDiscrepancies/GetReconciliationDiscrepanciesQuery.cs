using Finance.Common.Application.Messaging;
using Finance.Modules.Ledgers.Domain.Reconciliation;

namespace Finance.Modules.Ledgers.Application.Reconciliation.GetReconciliationDiscrepancies;

public sealed record GetReconciliationDiscrepanciesQuery(
    ReconciliationDiscrepancyStatus? Status = null,
    Guid? AccountId = null) : IQuery<IReadOnlyList<ReconciliationDiscrepancyResponse>>;
