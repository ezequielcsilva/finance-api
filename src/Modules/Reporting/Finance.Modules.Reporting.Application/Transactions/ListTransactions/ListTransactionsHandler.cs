using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;

namespace Finance.Modules.Reporting.Application.Transactions.ListTransactions;

public sealed class ListTransactionsHandler(ITransactionTimelineReader reader, ICurrentTenant currentTenant)
    : IQueryHandler<ListTransactionsQuery, ListTransactionsResponse>
{
    public async Task<Result<ListTransactionsResponse>> Handle(
        ListTransactionsQuery request,
        CancellationToken cancellationToken)
    {
        Guid tenantId = currentTenant.GetRequiredTenantId();

        DateOnly from = request.From ?? DateOnly.FromDateTime(DateTime.UtcNow).AddMonths(-1);
        DateOnly to = request.To ?? DateOnly.FromDateTime(DateTime.UtcNow).AddMonths(1);
        int page = Math.Max(1, request.Page);
        int pageSize = Math.Clamp(request.PageSize, 1, 100);

        (IReadOnlyList<TransactionListItemDto> items, int totalCount) = await reader.GetTimelineAsync(
            tenantId,
            request.AccountId,
            request.CreditCardId,
            from,
            to,
            request.Type,
            request.CategoryId,
            page,
            pageSize,
            request.IncludePlanned,
            cancellationToken);

        return Result.Success(new ListTransactionsResponse(items, totalCount, page, pageSize));
    }
}
