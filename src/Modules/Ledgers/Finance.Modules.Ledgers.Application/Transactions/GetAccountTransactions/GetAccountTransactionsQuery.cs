using Finance.Common.Application.Messaging;

namespace Finance.Modules.Ledgers.Application.Transactions.GetAccountTransactions;

public sealed record GetAccountTransactionsQuery(
    Guid AccountId,
    DateOnly? From = null,
    DateOnly? To = null,
    int Page = 1,
    int PageSize = 50) : IQuery<GetAccountTransactionsResponse>;
