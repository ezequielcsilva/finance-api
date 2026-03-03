using Finance.Modules.Cash.IntegrationEvents;
using Finance.Modules.CreditCards.IntegrationEvents;
using Finance.Modules.Reporting.Application.Transactions.ListTransactions;

namespace Finance.Modules.Reporting.Infrastructure.Transactions;

internal sealed class TransactionTimelineReader(
    ITransactionReader transactionReader,
    IRecurringOccurrenceReader recurringOccurrenceReader,
    ICardMetaReader cardMetaReader) : ITransactionTimelineReader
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

        (IReadOnlyList<TransactionDto> actualTransactions, _) = await transactionReader
            .GetByTenantAndDateRangeAsync(tenantId, accountId, from, to, take, cancellationToken);

        List<TransactionListItemDto> items = [];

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
                t.TagIds));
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
                    []));
            }

            IReadOnlyList<CardMetaDto> cards = await cardMetaReader.GetByTenantAsync(tenantId, creditCardId, cancellationToken);

            foreach (CardMetaDto card in cards)
            {
                IEnumerable<DateTime> billDueDates = GetBillDueDatesInRange(card, from, to);
                foreach (DateTime dueDate in billDueDates)
                {
                    items.Add(new TransactionListItemDto(
                        "PlannedCreditCardBill",
                        null,
                        dueDate,
                        0m,
                        $"Fatura {card.Name}",
                        null,
                        card.CardId,
                        null,
                        null,
                        null,
                        []));
                }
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

    private static List<DateTime> GetBillDueDatesInRange(CardMetaDto card, DateOnly from, DateOnly to)
    {
        var results = new List<DateTime>();
        var cursor = from.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var rangeEnd = to.ToDateTime(TimeOnly.MaxValue, DateTimeKind.Utc);

        int month = cursor.Month;
        int year = cursor.Year;
        int maxIterations = 120;

        for (int i = 0; i < maxIterations; i++)
        {
            int day = Math.Min(card.DueDay, DateTime.DaysInMonth(year, month));
            var dueDate = new DateTime(year, month, day, 23, 59, 59, DateTimeKind.Utc);

            if (dueDate >= cursor && dueDate <= rangeEnd)
            {
                results.Add(dueDate);
            }

            if (dueDate > rangeEnd)
            {
                break;
            }

            month++;
            if (month > 12)
            {
                month = 1;
                year++;
            }
        }

        return results;
    }
}
