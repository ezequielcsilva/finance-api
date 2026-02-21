using Finance.Modules.Ledger.Application.FinancialInsights;
using Finance.Modules.Ledger.Domain;
using Microsoft.Extensions.Configuration;
using Npgsql;

namespace Finance.Modules.Ledger.Infrastructure.FinancialInsights;

internal sealed class FinancialSnapshotReader : IFinancialSnapshotReader
{
    private readonly string _connectionString;

    public FinancialSnapshotReader(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("Database")
            ?? throw new InvalidOperationException("Database connection string is required");
    }

    public async Task<FinancialSnapshot?> ReadAsync(Guid tenantId, CancellationToken cancellationToken = default)
    {
        await using var connection = new NpgsqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);

        var ledgerBalances = await GetLedgerBalancesAsync(connection, tenantId, cancellationToken);
        var totalBalance = ledgerBalances.Sum(b => b.Balance);

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var obligations30d = await GetObligationsInRangeAsync(connection, tenantId, today, today.AddDays(30), cancellationToken);
        var obligations60d = await GetObligationsInRangeAsync(connection, tenantId, today, today.AddDays(60), cancellationToken);
        var obligations90d = await GetObligationsInRangeAsync(connection, tenantId, today, today.AddDays(90), cancellationToken);

        var plannedObligations30d = await GetPlannedObligationsAsync(connection, tenantId, today, today.AddDays(30), cancellationToken);
        var bills = await GetBillsAsync(connection, tenantId, cancellationToken);
        var transferPlanMonthly = await GetTransferPlanMonthlyTotalAsync(connection, tenantId, cancellationToken);
        var creditCards = await GetCreditCardsAsync(connection, tenantId, cancellationToken);
        var goals = await GetGoalsAsync(connection, tenantId, cancellationToken);

        var monthlyCommitment = ComputeMonthlyCommitment(bills, goals, transferPlanMonthly);
        var projectedFreeCash30d = totalBalance - obligations30d - creditCards.Sum(c => c.CurrentBalance);

        return new FinancialSnapshot(
            TenantId: tenantId,
            TotalBalance: totalBalance,
            Obligations30d: obligations30d,
            Obligations60d: obligations60d,
            Obligations90d: obligations90d,
            ProjectedFreeCash30d: projectedFreeCash30d,
            MonthlyCommitment: monthlyCommitment,
            PreviousMonthlyCommitment: monthlyCommitment,
            LedgerBalances: ledgerBalances,
            PlannedObligations30d: plannedObligations30d,
            Bills: bills,
            CreditCards: creditCards,
            Goals: goals);
    }

    private static async Task<List<LedgerBalanceDto>> GetLedgerBalancesAsync(
        NpgsqlConnection connection,
        Guid tenantId,
        CancellationToken cancellationToken)
    {
        var results = new List<LedgerBalanceDto>();

        await using var cmd = connection.CreateCommand();
        cmd.CommandText = @"
            SELECT l.id, l.name,
                COALESCE(SUM(t.amount), 0) as balance
            FROM ledger.ledgers l
            LEFT JOIN ledger.accounts a ON a.ledger_id = l.id AND a.tenant_id = @tenantId
            LEFT JOIN ledger.transactions t ON t.account_id = a.id AND t.tenant_id = @tenantId
            WHERE l.tenant_id = @tenantId
            GROUP BY l.id, l.name";
        cmd.Parameters.AddWithValue("@tenantId", tenantId);

        await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            results.Add(new LedgerBalanceDto(
                reader.GetGuid(0),
                reader.GetString(1),
                reader.GetDecimal(2)));
        }

        return results;
    }

    private static async Task<decimal> GetObligationsInRangeAsync(
        NpgsqlConnection connection,
        Guid tenantId,
        DateOnly startDate,
        DateOnly endDate,
        CancellationToken cancellationToken)
    {
        await using var cmd = connection.CreateCommand();
        cmd.CommandText = @"
            SELECT COALESCE(SUM(ABS(amount)), 0)
            FROM ledger.planned_transactions
            WHERE tenant_id = @tenantId
            AND planned_date >= @startDate
            AND planned_date <= @endDate
            AND status = 'Planned'
            AND amount < 0";
        cmd.Parameters.AddWithValue("@tenantId", tenantId);
        cmd.Parameters.AddWithValue("@startDate", startDate);
        cmd.Parameters.AddWithValue("@endDate", endDate);

        var result = await cmd.ExecuteScalarAsync(cancellationToken);
        return result is DBNull or null ? 0m : Convert.ToDecimal(result);
    }

    private static async Task<List<PlannedObligationDto>> GetPlannedObligationsAsync(
        NpgsqlConnection connection,
        Guid tenantId,
        DateOnly startDate,
        DateOnly endDate,
        CancellationToken cancellationToken)
    {
        var results = new List<PlannedObligationDto>();

        await using var cmd = connection.CreateCommand();
        cmd.CommandText = @"
            SELECT ledger_id, planned_date, amount, source_type, source_id
            FROM ledger.planned_transactions
            WHERE tenant_id = @tenantId
            AND planned_date >= @startDate
            AND planned_date <= @endDate
            AND status = 'Planned'
            AND amount < 0
            ORDER BY planned_date, amount";
        cmd.Parameters.AddWithValue("@tenantId", tenantId);
        cmd.Parameters.AddWithValue("@startDate", startDate);
        cmd.Parameters.AddWithValue("@endDate", endDate);

        await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            results.Add(new PlannedObligationDto(
                reader.GetGuid(0),
                DateOnly.FromDateTime(reader.GetDateTime(1)),
                reader.GetDecimal(2),
                reader.GetString(3),
                reader.IsDBNull(4) ? null : reader.GetGuid(4)));
        }

        return results;
    }

    private static async Task<List<BillDueDto>> GetBillsAsync(
        NpgsqlConnection connection,
        Guid tenantId,
        CancellationToken cancellationToken)
    {
        var results = new List<BillDueDto>();

        await using var cmd = connection.CreateCommand();
        cmd.CommandText = @"
            SELECT id, ledger_id, name, amount, due_day, is_essential
            FROM ledger.bills
            WHERE tenant_id = @tenantId";
        cmd.Parameters.AddWithValue("@tenantId", tenantId);

        await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            results.Add(new BillDueDto(
                reader.GetGuid(0),
                reader.GetGuid(1),
                reader.GetString(2),
                reader.GetDecimal(3),
                reader.GetInt32(4),
                reader.GetBoolean(5)));
        }

        return results;
    }

    private static async Task<List<CardInfoDto>> GetCreditCardsAsync(
        NpgsqlConnection connection,
        Guid tenantId,
        CancellationToken cancellationToken)
    {
        var results = new List<CardInfoDto>();

        await using var cmd = connection.CreateCommand();
        cmd.CommandText = @"
            SELECT a.id, a.name, a.credit_limit, a.closing_day, a.due_day,
                COALESCE(SUM(t.amount), 0) as balance
            FROM ledger.accounts a
            LEFT JOIN ledger.transactions t ON t.account_id = a.id AND t.tenant_id = a.tenant_id
            WHERE a.tenant_id = @tenantId AND a.account_type = 1
            GROUP BY a.id, a.name, a.credit_limit, a.closing_day, a.due_day";
        cmd.Parameters.AddWithValue("@tenantId", tenantId);

        await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            var balance = reader.GetDecimal(5);
            var currentBalance = balance < 0 ? -balance : 0m;

            results.Add(new CardInfoDto(
                reader.GetGuid(0),
                reader.GetString(1),
                reader.IsDBNull(2) ? null : reader.GetDecimal(2),
                currentBalance,
                reader.IsDBNull(3) ? null : reader.GetInt32(3),
                reader.IsDBNull(4) ? null : reader.GetInt32(4)));
        }

        return results;
    }

    private static async Task<List<GoalDto>> GetGoalsAsync(
        NpgsqlConnection connection,
        Guid tenantId,
        CancellationToken cancellationToken)
    {
        var results = new List<GoalDto>();

        await using var cmd = connection.CreateCommand();
        cmd.CommandText = @"
            SELECT id, ledger_id, name, monthly_contribution, target_amount, target_date, is_active
            FROM ledger.goals
            WHERE tenant_id = @tenantId";
        cmd.Parameters.AddWithValue("@tenantId", tenantId);

        await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            results.Add(new GoalDto(
                reader.GetGuid(0),
                reader.GetGuid(1),
                reader.GetString(2),
                reader.GetDecimal(3),
                reader.IsDBNull(4) ? null : reader.GetDecimal(4),
                reader.IsDBNull(5) ? null : DateOnly.FromDateTime(reader.GetDateTime(5)),
                reader.GetBoolean(6)));
        }

        return results;
    }

    private static async Task<decimal> GetTransferPlanMonthlyTotalAsync(
        NpgsqlConnection connection,
        Guid tenantId,
        CancellationToken cancellationToken)
    {
        await using var cmd = connection.CreateCommand();
        cmd.CommandText = @"
            SELECT COALESCE(SUM(fixed_amount), 0)
            FROM ledger.transfer_plans
            WHERE tenant_id = @tenantId AND is_enabled";
        cmd.Parameters.AddWithValue("@tenantId", tenantId);

        var result = await cmd.ExecuteScalarAsync(cancellationToken);
        return result is DBNull or null ? 0m : Convert.ToDecimal(result);
    }

    private static decimal ComputeMonthlyCommitment(
        IReadOnlyList<BillDueDto> bills,
        IReadOnlyList<GoalDto> goals,
        decimal transferPlanMonthly)
    {
        var billsMonthly = bills.Sum(b => b.Amount);
        var goalsMonthly = goals.Where(g => g.IsActive).Sum(g => g.MonthlyContribution);
        return billsMonthly + goalsMonthly + transferPlanMonthly;
    }
}
