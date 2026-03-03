using Finance.Common.Application.Messaging;
using Finance.Common.Domain;

namespace Finance.Modules.Reporting.Application.Transactions.ListTransactions;

public sealed record ListTransactionsQuery(
    Guid? AccountId = null,
    Guid? CreditCardId = null,
    DateOnly? From = null,
    DateOnly? To = null,
    string? Type = null,
    Guid? CategoryId = null,
    int Page = 1,
    int PageSize = 20,
    bool IncludePlanned = true) : IQuery<ListTransactionsResponse>;
