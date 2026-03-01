#pragma warning disable IDE0007, IDE0008, IDE0011
using System.Data.Common;
using Dapper;
using Finance.Common.Application.Data;
using Finance.Modules.Reporting.Application.Dashboard.GetBudgetVsActual;

namespace Finance.Modules.Reporting.Infrastructure.Dashboard;

internal sealed class BudgetVsActualDataReader(IDbConnectionFactory dbConnectionFactory)
    : IBudgetVsActualDataReader
{
    public async Task<BudgetVsActualResponse> ReadAsync(
        Guid tenantId,
        int year,
        int month,
        Guid? ledgerId,
        CancellationToken cancellationToken = default)
    {
        (DateTime fromUtc, DateTime toUtc) = ComputeDateRange(year, month);
        DateTime cutoffAtUtc = toUtc;

        await using DbConnection connection = await dbConnectionFactory.OpenConnectionAsync();

        // 1) Budgets do período (budgets schema); nome da categoria via taxonomy (read-only)
        const string budgetsSql = """
            SELECT b.id, b.ledger_id AS LedgerId, b.category_id AS CategoryId,
                   b.amount AS Amount, b.currency_code AS CurrencyCode,
                   c.name AS CategoryName
            FROM budgets.category_budgets b
            LEFT JOIN taxonomy.categories c ON b.category_id = c.id AND c.tenant_id = @TenantId
            WHERE b.tenant_id = @TenantId
              AND b.period_year = @Year
              AND b.period_month = @Month
              AND (@LedgerId IS NULL OR b.ledger_id = @LedgerId)
            """;

        var budgetRows = await connection.QueryAsync<BudgetRow>(
            new CommandDefinition(
                budgetsSql,
                new { TenantId = tenantId, Year = year, Month = month, LedgerId = ledgerId },
                cancellationToken: cancellationToken));

        // 2) Gastos reais por categoria (despesas; amount < 0)
        const string expensesSql = """
            SELECT
                t.category_id AS CategoryId,
                c.name AS CategoryName,
                SUM(CASE WHEN t.amount < 0 THEN -t.amount ELSE 0 END) AS ActualAmount
            FROM cash.transactions t
            INNER JOIN cash.accounts a ON t.account_id = a.id
            LEFT JOIN taxonomy.categories c ON t.category_id = c.id AND c.tenant_id = @TenantId
            WHERE t.tenant_id = @TenantId
              AND t.occurred_at_utc >= @FromUtc
              AND t.occurred_at_utc <= @ToUtc
              AND (@LedgerId IS NULL OR a.ledger_id = @LedgerId)
              AND t.amount < 0
              AND t.category_id IS NOT NULL
            GROUP BY t.category_id, c.name
            """;

        var expenseRows = await connection.QueryAsync<ExpenseRow>(
            new CommandDefinition(
                expensesSql,
                new
                {
                    TenantId = tenantId,
                    FromUtc = fromUtc,
                    ToUtc = toUtc,
                    LedgerId = ledgerId
                },
                cancellationToken: cancellationToken));

        Dictionary<Guid, decimal> actualByCategory = expenseRows
            .ToDictionary(r => r.CategoryId, r => r.ActualAmount);

        // 3) Cruzar budgets + gastos; incluir categorias com meta mesmo sem gasto
        var items = budgetRows
            .Select(b =>
            {
                decimal actualAmount = actualByCategory.GetValueOrDefault(b.CategoryId, 0m);
                return new BudgetVsActualItemDto(
                    b.Id,
                    b.CategoryId,
                    b.CategoryName,
                    b.Amount,
                    actualAmount,
                    b.CurrencyCode);
            })
            .OrderBy(x => x.CategoryName)
            .ToList();

        return new BudgetVsActualResponse(year, month, cutoffAtUtc, items);
    }

    private static (DateTime FromUtc, DateTime ToUtc) ComputeDateRange(int year, int month)
    {
        DateTime fromUtc = new DateTime(year, month, 1, 0, 0, 0, DateTimeKind.Utc);
        DateTime toUtc = new DateTime(year, month, DateTime.DaysInMonth(year, month), 23, 59, 59, DateTimeKind.Utc);
        return (fromUtc, toUtc);
    }

    private sealed record BudgetRow(Guid Id, Guid? LedgerId, Guid CategoryId, decimal Amount, string CurrencyCode, string? CategoryName);

    private sealed record ExpenseRow(Guid CategoryId, string? CategoryName, decimal ActualAmount);
}
