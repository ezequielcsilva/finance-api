using System.Globalization;
using Finance.Common.Application.Clock;
using Finance.Common.Application.Shared;
using Finance.Modules.Ledgers.Application.FinancialInsights;
using Finance.Modules.Ledgers.Domain;
using Microsoft.Extensions.Configuration;
using Npgsql;

namespace Finance.Modules.Ledgers.Infrastructure.FinancialInsights;

internal sealed class FinancialSnapshotReader : IFinancialSnapshotReader
{
    private readonly string _connectionString;
    private readonly IDateTimeProvider _dateTimeProvider;

    public FinancialSnapshotReader(IConfiguration configuration, IDateTimeProvider dateTimeProvider)
    {
        _connectionString = configuration.GetConnectionString("Database")
            ?? throw new InvalidOperationException("Database connection string is required");
        _dateTimeProvider = dateTimeProvider;
    }

    public async Task<FinancialSnapshot?> ReadAsync(Guid tenantId, CancellationToken cancellationToken = default)
    {
        var connection = new NpgsqlConnection(_connectionString);
        try
        {
            await connection.OpenAsync(cancellationToken);

        List<LedgerBalanceDto> ledgerBalances = await GetLedgerBalancesAsync(connection, tenantId, cancellationToken);
        decimal totalBalance = ledgerBalances.Sum(b => b.Balance);

        var today = DateOnly.FromDateTime(_dateTimeProvider.UtcNow);
        decimal monthlyIncome = await GetMonthlyIncomeCurrentMonthAsync(connection, tenantId, today, cancellationToken);

        decimal obligations60d = await GetObligationsInRangeAsync(connection, tenantId, today, today.AddDays(60), cancellationToken);
        decimal obligations90d = await GetObligationsInRangeAsync(connection, tenantId, today, today.AddDays(90), cancellationToken);
        decimal plannedIncomes30d = await GetPlannedIncomesInRangeAsync(connection, tenantId, today, today.AddDays(30), cancellationToken);

        List<PlannedObligationDto> plannedObligations30d = await GetPlannedObligationsAsync(connection, tenantId, today, today.AddDays(30), cancellationToken);
        List<BillDueDto> bills = await GetBillsAsync(connection, tenantId, cancellationToken);
        decimal transferPlanMonthly = await GetTransferPlanMonthlyTotalAsync(connection, tenantId, cancellationToken);
        List<CardInfoDto> creditCards = await GetCreditCardsAsync(connection, tenantId, cancellationToken);
        List<GoalDto> goals = await GetGoalsAsync(connection, tenantId, cancellationToken);

        decimal monthlyCommitment = ComputeMonthlyCommitment(bills, goals, transferPlanMonthly);
        decimal goalsReservations30d = goals.Where(g => g.IsActive).Sum(g => g.MonthlyContribution);
        decimal obligationsExcludingGoals30d = await GetObligationsExcludingGoalsInRangeAsync(connection, tenantId, today, today.AddDays(30), cancellationToken);
        decimal obligations30d = obligationsExcludingGoals30d + goalsReservations30d;
        decimal totalBalanceProjected = totalBalance + plannedIncomes30d - obligations30d;
        decimal projectedFreeCash30d = totalBalanceProjected - creditCards.Sum(c => c.CurrentBalance);

        return new FinancialSnapshot(
            TenantId: tenantId,
            TotalBalance: totalBalance,
            MonthlyIncome: monthlyIncome,
            TotalBalanceProjected: totalBalanceProjected,
            PlannedIncomes30d: plannedIncomes30d,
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
        finally
        {
            await connection.DisposeAsync();
        }
    }

    private static async Task<List<LedgerBalanceDto>> GetLedgerBalancesAsync(
        NpgsqlConnection connection,
        Guid tenantId,
        CancellationToken cancellationToken)
    {
        var results = new List<LedgerBalanceDto>();

        using NpgsqlCommand cmd = connection.CreateCommand();
        cmd.CommandText = @"
            SELECT l.id, l.name,
                COALESCE(SUM(t.amount), 0) as balance,
                l.""type"" as ledger_type
            FROM ledger.ledgers l
            LEFT JOIN ledger.accounts a ON a.ledger_id = l.id AND a.tenant_id = @tenantId
            LEFT JOIN ledger.transactions t ON t.account_id = a.id AND t.tenant_id = @tenantId
            WHERE l.tenant_id = @tenantId
            GROUP BY l.id, l.name, l.""type""";
        cmd.Parameters.AddWithValue("@tenantId", tenantId);

        NpgsqlDataReader reader = await cmd.ExecuteReaderAsync(cancellationToken);
        try
        {
            while (await reader.ReadAsync(cancellationToken))
            {
                results.Add(new LedgerBalanceDto(
                    reader.GetGuid(0),
                    reader.GetString(1),
                    reader.GetDecimal(2),
                    reader.GetInt32(3)));
            }
        }
        finally
        {
            await reader.DisposeAsync();
        }

        return results;
    }

    /// <summary>
    /// Renda mensal = soma de todas as entradas (amount > 0) do mês corrente, de todas as contas.
    /// Exclui transferências (transfer_group_id IS NULL) para não contar movimentações entre contas próprias.
    /// </summary>
    private static async Task<decimal> GetMonthlyIncomeCurrentMonthAsync(
        NpgsqlConnection connection,
        Guid tenantId,
        DateOnly today,
        CancellationToken cancellationToken)
    {
        var monthStart = new DateOnly(today.Year, today.Month, 1);
        int daysInMonth = DateTime.DaysInMonth(today.Year, today.Month);
        var monthEnd = new DateOnly(today.Year, today.Month, daysInMonth);

        using NpgsqlCommand cmd = connection.CreateCommand();
        cmd.CommandText = @"
            SELECT COALESCE(SUM(t.amount), 0)
            FROM ledger.transactions t
            WHERE t.tenant_id = @tenantId
            AND t.amount > 0
            AND t.transfer_group_id IS NULL
            AND t.occurred_at_utc::date >= @monthStart
            AND t.occurred_at_utc::date <= @monthEnd";
        cmd.Parameters.AddWithValue("@tenantId", tenantId);
        cmd.Parameters.AddWithValue("@monthStart", monthStart);
        cmd.Parameters.AddWithValue("@monthEnd", monthEnd);

        object? result = await cmd.ExecuteScalarAsync(cancellationToken);
        return result is DBNull or null ? 0m : Convert.ToDecimal(result, CultureInfo.InvariantCulture);
    }

    private static async Task<decimal> GetObligationsInRangeAsync(
        NpgsqlConnection connection,
        Guid tenantId,
        DateOnly startDate,
        DateOnly endDate,
        CancellationToken cancellationToken)
    {
        using NpgsqlCommand cmd = connection.CreateCommand();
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

        object? result = await cmd.ExecuteScalarAsync(cancellationToken);
        return result is DBNull or null ? 0m : Convert.ToDecimal(result, CultureInfo.InvariantCulture);
    }

    private static async Task<decimal> GetObligationsExcludingGoalsInRangeAsync(
        NpgsqlConnection connection,
        Guid tenantId,
        DateOnly startDate,
        DateOnly endDate,
        CancellationToken cancellationToken)
    {
        using NpgsqlCommand cmd = connection.CreateCommand();
        cmd.CommandText = @"
            SELECT COALESCE(SUM(ABS(amount)), 0)
            FROM ledger.planned_transactions
            WHERE tenant_id = @tenantId
            AND planned_date >= @startDate
            AND planned_date <= @endDate
            AND status = 'Planned'
            AND amount < 0
            AND (source_type IS NULL OR source_type != 'Goal')";
        cmd.Parameters.AddWithValue("@tenantId", tenantId);
        cmd.Parameters.AddWithValue("@startDate", startDate);
        cmd.Parameters.AddWithValue("@endDate", endDate);

        object? result = await cmd.ExecuteScalarAsync(cancellationToken);
        return result is DBNull or null ? 0m : Convert.ToDecimal(result, CultureInfo.InvariantCulture);
    }

    private static async Task<decimal> GetPlannedIncomesInRangeAsync(
        NpgsqlConnection connection,
        Guid tenantId,
        DateOnly startDate,
        DateOnly endDate,
        CancellationToken cancellationToken)
    {
        using NpgsqlCommand cmd = connection.CreateCommand();
        cmd.CommandText = @"
            SELECT COALESCE(SUM(amount), 0)
            FROM ledger.planned_transactions
            WHERE tenant_id = @tenantId
            AND planned_date >= @startDate
            AND planned_date <= @endDate
            AND status = 'Planned'
            AND amount > 0";
        cmd.Parameters.AddWithValue("@tenantId", tenantId);
        cmd.Parameters.AddWithValue("@startDate", startDate);
        cmd.Parameters.AddWithValue("@endDate", endDate);

        object? result = await cmd.ExecuteScalarAsync(cancellationToken);
        return result is DBNull or null ? 0m : Convert.ToDecimal(result, CultureInfo.InvariantCulture);
    }

    private static async Task<List<PlannedObligationDto>> GetPlannedObligationsAsync(
        NpgsqlConnection connection,
        Guid tenantId,
        DateOnly startDate,
        DateOnly endDate,
        CancellationToken cancellationToken)
    {
        var results = new List<PlannedObligationDto>();

        using NpgsqlCommand cmd = connection.CreateCommand();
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

        NpgsqlDataReader reader = await cmd.ExecuteReaderAsync(cancellationToken);
        try
        {
            while (await reader.ReadAsync(cancellationToken))
            {
                results.Add(new PlannedObligationDto(
                    reader.GetGuid(0),
                    DateOnly.FromDateTime(reader.GetDateTime(1)),
                    reader.GetDecimal(2),
                    reader.GetString(3),
                    await reader.IsDBNullAsync(4, cancellationToken) ? null : reader.GetGuid(4)));
            }
        }
        finally
        {
            await reader.DisposeAsync();
        }

        return results;
    }

    private static async Task<List<BillDueDto>> GetBillsAsync(
        NpgsqlConnection connection,
        Guid tenantId,
        CancellationToken cancellationToken)
    {
        var results = new List<BillDueDto>();

        using NpgsqlCommand cmd = connection.CreateCommand();
        cmd.CommandText = @"
            SELECT id, ledger_id, name, amount, due_day, is_essential
            FROM ledger.bills
            WHERE tenant_id = @tenantId";
        cmd.Parameters.AddWithValue("@tenantId", tenantId);

        NpgsqlDataReader reader = await cmd.ExecuteReaderAsync(cancellationToken);
        try
        {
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
        }
        finally
        {
            await reader.DisposeAsync();
        }

        return results;
    }

    private static async Task<List<CardInfoDto>> GetCreditCardsAsync(
        NpgsqlConnection connection,
        Guid tenantId,
        CancellationToken cancellationToken)
    {
        var results = new List<CardInfoDto>();

        using NpgsqlCommand cmd = connection.CreateCommand();
        cmd.CommandText = @"
            SELECT a.id, a.name, a.credit_limit, a.closing_day, a.due_day,
                COALESCE(SUM(t.amount), 0) as balance
            FROM ledger.accounts a
            LEFT JOIN ledger.transactions t ON t.account_id = a.id AND t.tenant_id = a.tenant_id
            WHERE a.tenant_id = @tenantId AND a.account_type = 1
            GROUP BY a.id, a.name, a.credit_limit, a.closing_day, a.due_day";
        cmd.Parameters.AddWithValue("@tenantId", tenantId);

        NpgsqlDataReader reader = await cmd.ExecuteReaderAsync(cancellationToken);
        try
        {
            while (await reader.ReadAsync(cancellationToken))
            {
                decimal balance = reader.GetDecimal(5);
                decimal currentBalance = balance < 0 ? -balance : 0m;

                results.Add(new CardInfoDto(
                    reader.GetGuid(0),
                    reader.GetString(1),
                    await reader.IsDBNullAsync(2, cancellationToken) ? null : reader.GetDecimal(2),
                    currentBalance,
                    await reader.IsDBNullAsync(3, cancellationToken) ? null : reader.GetInt32(3),
                    await reader.IsDBNullAsync(4, cancellationToken) ? null : reader.GetInt32(4)));
            }
        }
        finally
        {
            await reader.DisposeAsync();
        }

        return results;
    }

    private static async Task<List<GoalDto>> GetGoalsAsync(
        NpgsqlConnection connection,
        Guid tenantId,
        CancellationToken cancellationToken)
    {
        var results = new List<GoalDto>();

        using NpgsqlCommand cmd = connection.CreateCommand();
        cmd.CommandText = @"
            SELECT id, ledger_id, name, monthly_contribution, target_amount, target_date, is_active
            FROM ledger.goals
            WHERE tenant_id = @tenantId";
        cmd.Parameters.AddWithValue("@tenantId", tenantId);

        NpgsqlDataReader reader = await cmd.ExecuteReaderAsync(cancellationToken);
        try
        {
            while (await reader.ReadAsync(cancellationToken))
            {
                results.Add(new GoalDto(
                    reader.GetGuid(0),
                    reader.GetGuid(1),
                    reader.GetString(2),
                    reader.GetDecimal(3),
                    await reader.IsDBNullAsync(4, cancellationToken) ? null : reader.GetDecimal(4),
                    await reader.IsDBNullAsync(5, cancellationToken) ? null : DateOnly.FromDateTime(reader.GetDateTime(5)),
                    reader.GetBoolean(6)));
            }
        }
        finally
        {
            await reader.DisposeAsync();
        }

        return results;
    }

    private static async Task<decimal> GetTransferPlanMonthlyTotalAsync(
        NpgsqlConnection connection,
        Guid tenantId,
        CancellationToken cancellationToken)
    {
        using NpgsqlCommand cmd = connection.CreateCommand();
        cmd.CommandText = @"
            SELECT COALESCE(SUM(fixed_amount), 0)
            FROM ledger.transfer_plans
            WHERE tenant_id = @tenantId AND is_enabled";
        cmd.Parameters.AddWithValue("@tenantId", tenantId);

        object? result = await cmd.ExecuteScalarAsync(cancellationToken);
        return result is DBNull or null ? 0m : Convert.ToDecimal(result, CultureInfo.InvariantCulture);
    }

    private static decimal ComputeMonthlyCommitment(
        IReadOnlyList<BillDueDto> bills,
        IReadOnlyList<GoalDto> goals,
        decimal transferPlanMonthly)
    {
        decimal billsMonthly = bills.Sum(b => b.Amount);
        decimal goalsMonthly = goals.Where(g => g.IsActive).Sum(g => g.MonthlyContribution);
        return billsMonthly + goalsMonthly + transferPlanMonthly;
    }
}
