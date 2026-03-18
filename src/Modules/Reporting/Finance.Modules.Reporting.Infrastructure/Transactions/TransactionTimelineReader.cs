using Finance.Modules.Cash.IntegrationEvents;
using Finance.Modules.CreditCards.IntegrationEvents;
using Finance.Modules.Reporting.Application.Transactions.ListTransactions;

namespace Finance.Modules.Reporting.Infrastructure.Transactions;

internal sealed class TransactionTimelineReader(
    ITransactionReader transactionReader,
    IRecurringOccurrenceReader recurringOccurrenceReader,
    ICardStatementBalanceReader cardStatementBalanceReader,
    ICreditCardChargeReader creditCardChargeReader,
    ICreditCardPaymentReader creditCardPaymentReader) : ITransactionTimelineReader
{
    private const int MaxItemsPerSource = 10_000;

    public async Task<(IReadOnlyList<TransactionListItemDto> Items, int TotalCount)> GetTimelineAsync(
        Guid tenantId,
        Guid? accountId,
        Guid? creditCardId,
        DateOnly from,
        DateOnly to,
        string? type,
        Guid? categoryId,
        int page,
        int pageSize,
        bool includePlanned,
        CancellationToken cancellationToken = default)
    {
        int take = MaxItemsPerSource;
        List<TransactionListItemDto> items = [];

        bool isCreditCardOnly = creditCardId.HasValue && creditCardId.Value != Guid.Empty
            && (!accountId.HasValue || accountId.Value == Guid.Empty);

        if (isCreditCardOnly)
        {
            IReadOnlyList<CreditCardChargeDto> charges = await creditCardChargeReader
                .GetByOccurredAtRangeAsync(tenantId, creditCardId!.Value, from, to, cancellationToken);

            foreach (CreditCardChargeDto c in charges)
            {
                items.Add(new TransactionListItemDto(
                    "CreditCardCharge",
                    c.Id,
                    c.OccurredAtUtc,
                    c.Amount,
                    c.Description ?? string.Empty,
                    null,
                    creditCardId.Value,
                    null,
                    c.CategoryId,
                    c.Notes,
                    [],
                    null,
                    null));
            }

            IReadOnlyList<CreditCardPaymentDto> payments = await creditCardPaymentReader
                .GetByCardAndOccurredAtRangeAsync(tenantId, creditCardId.Value, from, to, cancellationToken);

            foreach (CreditCardPaymentDto p in payments)
            {
                items.Add(new TransactionListItemDto(
                    "CreditCardPayment",
                    p.Id,
                    p.OccurredAtUtc,
                    -p.Amount,
                    p.Description ?? "Pagamento fatura",
                    null,
                    creditCardId.Value,
                    null,
                    null,
                    null,
                    [],
                    null,
                    null));
            }
        }
        else
        {
            (IReadOnlyList<TransactionDto> actualTransactions, _) = await transactionReader
                .GetByTenantAndDateRangeAsync(tenantId, accountId, from, to, take, cancellationToken);

            foreach (TransactionDto t in actualTransactions)
            {
                items.Add(new TransactionListItemDto(
                    "Actual",
                    t.Id,
                    t.OccurredAtUtc,
                    t.Amount,
                    t.Description,
                    t.AccountId,
                    null,
                    null,
                    t.CategoryId,
                    t.Notes,
                    t.TagIds,
                    t.TransferGroupId,
                    t.TransferKind));
            }
        }

        if (includePlanned)
        {
            IReadOnlyList<RecurringOccurrenceDto> plannedOccurrences = await recurringOccurrenceReader
                .GetPlannedOccurrencesAsync(tenantId, accountId, creditCardId, from, to, cancellationToken);

            foreach (RecurringOccurrenceDto o in plannedOccurrences)
            {
                if (o.OccurrenceDate < o.NextOccurrenceUtc)
                {
                    continue;
                }

                items.Add(new TransactionListItemDto(
                    "PlannedRecurring",
                    null,
                    o.OccurrenceDate,
                    o.Amount,
                    o.Description,
                    o.AccountId,
                    o.CreditCardId,
                    o.RuleId,
                    o.CategoryId,
                    o.Notes,
                    [],
                    null,
                    null));
            }

            IReadOnlyList<CardStatementBalanceDto> statementBalances = await cardStatementBalanceReader
                .GetByDueDateRangeAsync(tenantId, creditCardId, from, to, null, cancellationToken);

            foreach (CardStatementBalanceDto stmt in statementBalances)
            {
                if (stmt.Balance <= 0m)
                {
                    continue;
                }

                var occurredAtUtc = stmt.DueDate.ToDateTime(TimeOnly.FromTimeSpan(TimeSpan.FromHours(12)), DateTimeKind.Utc);
                decimal amount = -stmt.Balance;

                items.Add(new TransactionListItemDto(
                    "PlannedCreditCardBill",
                    null,
                    occurredAtUtc,
                    amount,
                    $"Fatura {stmt.CardName}",
                    null,
                    stmt.CardId,
                    null,
                    null,
                    null,
                    [],
                    null,
                    null));
            }
        }

        List<TransactionListItemDto> filtered = ApplyFilters(items, type, categoryId);
        var sorted = filtered.OrderByDescending(x => x.OccurredAtUtc).ToList();
        int totalCount = sorted.Count;

        var paged = sorted
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        return (paged, totalCount);
    }

    private static List<TransactionListItemDto> ApplyFilters(
        List<TransactionListItemDto> items,
        string? type,
        Guid? categoryId)
    {
        IEnumerable<TransactionListItemDto> query = items;

        if (!string.IsNullOrWhiteSpace(type))
        {
            bool isOutcome = string.Equals(type, "Outcome", StringComparison.OrdinalIgnoreCase);
            bool isIncome = string.Equals(type, "Income", StringComparison.OrdinalIgnoreCase);
            if (isOutcome)
            {
                query = query.Where(x => x.Amount < 0);
            }
            else if (isIncome)
            {
                query = query.Where(x => x.Amount > 0);
            }
        }

        if (categoryId.HasValue && categoryId.Value != Guid.Empty)
        {
            query = query.Where(x => x.CategoryId == categoryId.Value);
        }

        return query.ToList();
    }
}
