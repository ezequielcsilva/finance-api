using Finance.Common.Application.Messaging;

namespace Finance.Modules.Pockets.Application.Pockets.GetPocketTransactions;

public sealed record GetPocketTransactionsQuery(
    Guid PocketId,
    DateOnly? From = null,
    DateOnly? To = null,
    int Page = 1,
    int PageSize = 50) : IQuery<AccountTransactionsResult>;
