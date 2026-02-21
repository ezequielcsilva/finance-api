using Finance.Common.Domain;

namespace Finance.Modules.Ledger.Application.PlannedTransactions.GetPlannedTransactions;

public interface IGetPlannedTransactionsHandler
{
    Task<Result<IReadOnlyList<PlannedTransactionResponse>>> Handle(GetPlannedTransactionsQuery query, CancellationToken cancellationToken = default);
}
