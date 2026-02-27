using Finance.Common.Application.Messaging;

namespace Finance.Modules.Ledgers.Application.PlannedTransactions.GetPlannedTransactions;

public sealed record GetPlannedTransactionsQuery(DateOnly? From = null, DateOnly? To = null, Guid? LedgerId = null) : IQuery<IReadOnlyList<PlannedTransactionResponse>>;
