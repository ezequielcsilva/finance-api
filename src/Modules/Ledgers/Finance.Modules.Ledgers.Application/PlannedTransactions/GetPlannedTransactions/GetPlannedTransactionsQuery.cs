using Finance.Common.Application.Messaging;

namespace Finance.Modules.Ledgers.Application.PlannedTransactions.GetPlannedTransactions;

public sealed record GetPlannedTransactionsQuery(int Year, int Month, Guid? LedgerId = null) : IQuery<IReadOnlyList<PlannedTransactionResponse>>;
