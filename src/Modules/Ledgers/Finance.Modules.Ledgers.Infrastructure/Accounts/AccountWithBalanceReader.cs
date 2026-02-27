using Finance.Modules.Ledgers.Application.Accounts.GetAccounts;
using Finance.Modules.Ledgers.Domain;
using Microsoft.Extensions.Configuration;
using Npgsql;

namespace Finance.Modules.Ledgers.Infrastructure.Accounts;

internal sealed class AccountWithBalanceReader : IAccountWithBalanceReader
{
    private const int ProjectionHorizonDays = 30;
    private readonly string _connectionString;

    public AccountWithBalanceReader(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("Database")
            ?? throw new InvalidOperationException("Database connection string is required");
    }

    public async Task<IReadOnlyList<AccountWithBalanceDto>> ReadAsync(
        Guid tenantId,
        Guid? ledgerId,
        CancellationToken cancellationToken = default)
    {
        await using var connection = new NpgsqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var endDate = today.AddDays(ProjectionHorizonDays);

        Dictionary<Guid, decimal> plannedImpactByAccount = await GetPlannedImpactByAccountAsync(
            connection, tenantId, ledgerId, today, endDate, cancellationToken);

        Dictionary<Guid, decimal> futureInstallmentsByAccount = await GetTotalFutureInstallmentsByAccountAsync(
            connection, tenantId, ledgerId, cancellationToken);

        const string baseSql = @"
            SELECT a.id, a.ledger_id, a.name, a.account_number, a.bank_id, b.name, a.agency, a.account_type,
                COALESCE(SUM(t.amount), 0) as balance,
                a.closing_day, a.due_day, a.credit_limit
            FROM ledger.accounts a
            LEFT JOIN ledger.banks b ON b.id = a.bank_id
            LEFT JOIN ledger.transactions t ON t.account_id = a.id AND t.tenant_id = a.tenant_id
            WHERE a.tenant_id = @tenantId";

        string sql = ledgerId.HasValue
            ? baseSql + " AND a.ledger_id = @ledgerId"
            : baseSql;

        sql += " GROUP BY a.id, a.ledger_id, a.name, a.account_number, a.bank_id, b.name, a.agency, a.account_type, a.closing_day, a.due_day, a.credit_limit ORDER BY a.name";

        await using NpgsqlCommand cmd = connection.CreateCommand();
        cmd.CommandText = sql;
        cmd.Parameters.AddWithValue("@tenantId", tenantId);
        if (ledgerId.HasValue)
        {
            cmd.Parameters.AddWithValue("@ledgerId", ledgerId.Value);
        }

        List<AccountWithBalanceDto> results = [];
        await using NpgsqlDataReader reader = await cmd.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            Guid accountId = reader.GetGuid(0);
            var accountType = (AccountType)reader.GetInt32(7);
            decimal balance = reader.GetDecimal(8);
            decimal plannedImpact = plannedImpactByAccount.GetValueOrDefault(accountId, 0m);
            decimal? balanceProjected = accountType == AccountType.CreditCard
                ? null
                : balance + plannedImpact;
            decimal? creditLimit = await reader.IsDBNullAsync(11, cancellationToken) ? null : reader.GetDecimal(11);

            decimal futureInstallments = futureInstallmentsByAccount.GetValueOrDefault(accountId, 0m);
            (decimal? committedLimit, decimal? availableLimit) = ComputeCreditCardLimitFields(accountType, creditLimit, balance, futureInstallments);

            results.Add(new AccountWithBalanceDto(
                accountId,
                reader.GetGuid(1),
                reader.GetString(2),
                reader.GetString(3),
                await reader.IsDBNullAsync(4, cancellationToken) ? null : reader.GetGuid(4),
                await reader.IsDBNullAsync(5, cancellationToken) ? null : reader.GetString(5),
                await reader.IsDBNullAsync(6, cancellationToken) ? null : reader.GetString(6),
                accountType,
                balance,
                balanceProjected,
                await reader.IsDBNullAsync(9, cancellationToken) ? null : reader.GetInt32(9),
                await reader.IsDBNullAsync(10, cancellationToken) ? null : reader.GetInt32(10),
                creditLimit,
                committedLimit,
                availableLimit));
        }

        return results;
    }

    /// <summary>
    /// Para cartão de crédito: limite comprometido (fatura atual + todas as parcelas futuras) e limite disponível.
    /// Só libera limite quando paga a parcela ou a fatura. Inclui todas as parcelas pendentes, não só 30 dias.
    /// </summary>
    private static (decimal? CommittedLimit, decimal? AvailableLimit) ComputeCreditCardLimitFields(
        AccountType accountType,
        decimal? creditLimit,
        decimal balance,
        decimal totalFutureInstallmentsSum)
    {
        if (accountType != AccountType.CreditCard || !creditLimit.HasValue)
        {
            return (null, null);
        }

        decimal faturaAtual = balance < 0 ? -balance : 0m;
        decimal parcelasFuturas = totalFutureInstallmentsSum < 0 ? -totalFutureInstallmentsSum : 0m;
        decimal committedLimit = faturaAtual + parcelasFuturas;
        decimal availableLimit = Math.Max(0m, creditLimit.Value - committedLimit);
        return (committedLimit, availableLimit);
    }

    /// <summary>
    /// Soma de todas as parcelas futuras (planned_transactions InstallmentPlan) por conta.
    /// Valores são negativos (débito no cartão). Usado para limite comprometido do cartão.
    /// </summary>
    private static async Task<Dictionary<Guid, decimal>> GetTotalFutureInstallmentsByAccountAsync(
        NpgsqlConnection connection,
        Guid tenantId,
        Guid? ledgerId,
        CancellationToken cancellationToken)
    {
        var result = new Dictionary<Guid, decimal>();

        string ledgerFilter = ledgerId.HasValue
            ? " AND pt.ledger_id = @ledgerId"
            : "";

        await using var cmd = connection.CreateCommand();
        cmd.CommandText = $@"
            SELECT ip.account_id, COALESCE(SUM(pt.amount), 0)
            FROM ledger.planned_transactions pt
            INNER JOIN ledger.installment_plans ip ON pt.source_type = 'InstallmentPlan' AND pt.source_id = ip.id AND ip.tenant_id = @tenantId
            WHERE pt.tenant_id = @tenantId
            AND pt.status = 'Planned'
            {ledgerFilter}
            GROUP BY ip.account_id";
        cmd.Parameters.AddWithValue("@tenantId", tenantId);
        if (ledgerId.HasValue)
        {
            cmd.Parameters.AddWithValue("@ledgerId", ledgerId.Value);
        }

        await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            result[reader.GetGuid(0)] = reader.GetDecimal(1);
        }

        return result;
    }

    /// <summary>
    /// Soma o impacto líquido de transações planejadas (próximos 30d) por conta.
    /// Considera Bills (payment_account_id), InstallmentPlans (account_id) e Goals (reserve_account_id).
    /// </summary>
    private static async Task<Dictionary<Guid, decimal>> GetPlannedImpactByAccountAsync(
        NpgsqlConnection connection,
        Guid tenantId,
        Guid? ledgerId,
        DateOnly startDate,
        DateOnly endDate,
        CancellationToken cancellationToken)
    {
        var impact = new Dictionary<Guid, decimal>();

        string ledgerFilter = ledgerId.HasValue
            ? " AND pt.ledger_id = @ledgerId"
            : "";

        await using var cmd = connection.CreateCommand();
        cmd.CommandText = $@"
            SELECT COALESCE(b.payment_account_id, ip.account_id, g.reserve_account_id) AS account_id, pt.amount
            FROM ledger.planned_transactions pt
            LEFT JOIN ledger.bills b ON pt.source_type = 'Bill' AND pt.source_id = b.id AND b.tenant_id = @tenantId
            LEFT JOIN ledger.installment_plans ip ON pt.source_type = 'InstallmentPlan' AND pt.source_id = ip.id AND ip.tenant_id = @tenantId
            LEFT JOIN ledger.goals g ON pt.source_type = 'Goal' AND pt.source_id = g.id AND g.tenant_id = @tenantId
            WHERE pt.tenant_id = @tenantId
            AND pt.planned_date >= @startDate
            AND pt.planned_date <= @endDate
            AND pt.status = 'Planned'
            AND (b.payment_account_id IS NOT NULL OR ip.account_id IS NOT NULL OR g.reserve_account_id IS NOT NULL)
            {ledgerFilter}";
        cmd.Parameters.AddWithValue("@tenantId", tenantId);
        cmd.Parameters.AddWithValue("@startDate", startDate);
        cmd.Parameters.AddWithValue("@endDate", endDate);
        if (ledgerId.HasValue)
        {
            cmd.Parameters.AddWithValue("@ledgerId", ledgerId.Value);
        }

        await using var reader = await cmd.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            Guid accountId = reader.GetGuid(0);
            decimal amount = reader.GetDecimal(1);
            if (!impact.TryGetValue(accountId, out decimal current))
            {
                current = 0m;
            }
            impact[accountId] = current + amount;
        }

        return impact;
    }
}
