using Finance.Modules.Analytics.Application.Dashboard.GetDashboardSummary;
using Microsoft.Extensions.Configuration;
using Npgsql;

namespace Finance.Modules.Analytics.Infrastructure.Dashboard;

internal sealed class DashboardDataReader : IDashboardDataReader
{
    private readonly string _connectionString;

    public DashboardDataReader(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("Database")
            ?? throw new InvalidOperationException("Database connection string is required");
    }

    public async Task<DashboardDataDto> ReadAsync(Guid tenantId, CancellationToken cancellationToken = default)
    {
        await using var connection = new NpgsqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);

        var ledgerBalances = await GetLedgerBalancesAsync(connection, tenantId, cancellationToken);
        var totalBalance = ledgerBalances.Sum(b => b.Balance);
        var obligations = await GetObligationsNext30DaysAsync(connection, tenantId, cancellationToken);
        var cardEstimate = 0m;

        var projectedFreeCash = totalBalance - obligations - cardEstimate;

        return new DashboardDataDto(
            TotalBalance: totalBalance,
            BurnRate: 0m,
            TotalObligationsNext30Days: obligations,
            TotalCardEstimateNext30Days: cardEstimate,
            ProjectedFreeCash: projectedFreeCash,
            LedgerBalances: ledgerBalances);
    }

    private static async Task<List<LedgerBalanceDto>> GetLedgerBalancesAsync(
        NpgsqlConnection connection,
        Guid tenantId,
        CancellationToken cancellationToken)
    {
        var results = new List<LedgerBalanceDto>();

        await using var ledgerCmd = connection.CreateCommand();
        ledgerCmd.CommandText = @"
            SELECT l.id, l.name,
                COALESCE(SUM(t.amount), 0) as balance
            FROM ledger.ledgers l
            LEFT JOIN ledger.accounts a ON a.ledger_id = l.id AND a.tenant_id = @tenantId
            LEFT JOIN ledger.transactions t ON t.account_id = a.id AND t.tenant_id = @tenantId
            WHERE l.tenant_id = @tenantId
            GROUP BY l.id, l.name";
        ledgerCmd.Parameters.AddWithValue("@tenantId", tenantId);

        await using var reader = await ledgerCmd.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            results.Add(new LedgerBalanceDto(
                reader.GetGuid(0),
                reader.GetString(1),
                reader.GetDecimal(2)));
        }

        return results;
    }

    private static async Task<decimal> GetObligationsNext30DaysAsync(
        NpgsqlConnection connection,
        Guid tenantId,
        CancellationToken cancellationToken)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var endDate = today.AddDays(30);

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
        cmd.Parameters.AddWithValue("@startDate", today);
        cmd.Parameters.AddWithValue("@endDate", endDate);

        var result = await cmd.ExecuteScalarAsync(cancellationToken);
        return result is DBNull or null ? 0m : Convert.ToDecimal(result);
    }
}
