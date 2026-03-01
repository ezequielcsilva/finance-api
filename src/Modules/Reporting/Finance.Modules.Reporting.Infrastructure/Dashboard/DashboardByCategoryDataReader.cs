#pragma warning disable IDE0007, IDE0008, IDE0011
using System.Data.Common;
using Dapper;
using Finance.Common.Application.Clock;
using Finance.Common.Application.Data;
using Finance.Modules.Reporting.Application.Dashboard.GetDashboardByCategory;

namespace Finance.Modules.Reporting.Infrastructure.Dashboard;

internal sealed class DashboardByCategoryDataReader(
    IDbConnectionFactory dbConnectionFactory,
    IDateTimeProvider dateTimeProvider) : IDashboardByCategoryDataReader
{
    public async Task<DashboardByCategoryResponse> ReadAsync(
        Guid tenantId,
        int? year,
        int? month,
        Guid? ledgerId,
        string? type,
        CancellationToken cancellationToken = default)
    {
        (DateTime fromUtc, DateTime toUtc) = ComputeDateRange(year, month);
        DateTime cutoffAtUtc = toUtc;

        bool isExpense = string.Equals(type, "expense", StringComparison.OrdinalIgnoreCase);
        bool isIncome = string.Equals(type, "income", StringComparison.OrdinalIgnoreCase);
        int typeFilter = 0;
        if (isExpense)
        {
            typeFilter = -1;
        }
        else if (isIncome)
        {
            typeFilter = 1;
        }

        await using DbConnection connection = await dbConnectionFactory.OpenConnectionAsync();

        const string sql = """
            SELECT
                t.category_id AS CategoryId,
                c.name AS CategoryName,
                SUM(t.amount) AS Amount
            FROM cash.transactions t
            INNER JOIN cash.accounts a ON t.account_id = a.id
            LEFT JOIN taxonomy.categories c ON t.category_id = c.id AND c.tenant_id = @TenantId
            WHERE t.tenant_id = @TenantId
              AND t.occurred_at_utc >= @FromUtc
              AND t.occurred_at_utc <= @ToUtc
              AND (@LedgerId IS NULL OR a.ledger_id = @LedgerId)
              AND (
                  (@TypeFilter = 0)
                  OR (@TypeFilter = -1 AND t.amount < 0)
                  OR (@TypeFilter = 1 AND t.amount > 0)
              )
              AND t.category_id IS NOT NULL
            GROUP BY t.category_id, c.name
            ORDER BY Amount ASC
            """;

        var rows = await connection.QueryAsync<ByCategoryRow>(
            new CommandDefinition(
                sql,
                new
                {
                    TenantId = tenantId,
                    FromUtc = fromUtc,
                    ToUtc = toUtc,
                    LedgerId = ledgerId,
                    TypeFilter = typeFilter
                },
                cancellationToken: cancellationToken));

        var items = rows
            .Select(r => new ByCategoryItemDto(r.CategoryId, r.CategoryName, r.Amount))
            .ToList();

        return new DashboardByCategoryResponse(cutoffAtUtc, items);
    }

    private (DateTime FromUtc, DateTime ToUtc) ComputeDateRange(int? year, int? month)
    {
        DateTime now = dateTimeProvider.UtcNow;
        if (year.HasValue && month.HasValue)
        {
            int y = year.Value;
            int m = month.Value;
            DateTime fromUtc = new DateTime(y, m, 1, 0, 0, 0, DateTimeKind.Utc);
            DateTime toUtc = new DateTime(y, m, DateTime.DaysInMonth(y, m), 23, 59, 59, DateTimeKind.Utc);
            return (fromUtc, toUtc);
        }
        DateTime monthStart = new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc);
        return (monthStart, now);
    }

    private sealed record ByCategoryRow(Guid CategoryId, string? CategoryName, decimal Amount);
}
