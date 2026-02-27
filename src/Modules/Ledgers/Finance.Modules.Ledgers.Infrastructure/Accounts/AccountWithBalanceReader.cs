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

        Dictionary<Guid, (decimal CurrentBill, DateOnly DueDate, decimal InstallmentsInCycle)> currentBillByAccount = await GetCurrentBillByAccountAsync(
            connection, tenantId, ledgerId, today, cancellationToken);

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
            var (currentBill, currentBillDueDate, installmentsInCycle) = currentBillByAccount.GetValueOrDefault(
                accountId, (0m, default, 0m));
            (decimal? committedLimit, decimal? availableLimit) = ComputeCreditCardLimitFields(
                accountType, creditLimit, currentBill, futureInstallments, installmentsInCycle);

            decimal? dtoCurrentBill = accountType == AccountType.CreditCard ? currentBill : null;
            DateOnly? dtoCurrentBillDueDate = accountType == AccountType.CreditCard && currentBillDueDate != default ? currentBillDueDate : null;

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
                dtoCurrentBill,
                dtoCurrentBillDueDate,
                committedLimit,
                availableLimit));
        }

        return results;
    }

    /// <summary>
    /// Para cartão de crédito: limite comprometido (fatura atual + parcelas de ciclos futuros) e limite disponível.
    /// currentBill já inclui as parcelas do ciclo atual; totalFutureInstallments inclui todas as parcelas.
    /// </summary>
    private static (decimal? CommittedLimit, decimal? AvailableLimit) ComputeCreditCardLimitFields(
        AccountType accountType,
        decimal? creditLimit,
        decimal currentBill,
        decimal totalFutureInstallmentsSum,
        decimal installmentsInCurrentCycleSum)
    {
        if (accountType != AccountType.CreditCard || !creditLimit.HasValue)
        {
            return (null, null);
        }

        decimal parcelasFuturas = totalFutureInstallmentsSum < 0 ? -totalFutureInstallmentsSum : 0m;
        decimal parcelasCicloAtual = installmentsInCurrentCycleSum < 0 ? -installmentsInCurrentCycleSum : 0m;
        decimal parcelasCiclosFuturos = Math.Max(0m, parcelasFuturas - parcelasCicloAtual);
        decimal committedLimit = currentBill + parcelasCiclosFuturos;
        decimal availableLimit = Math.Max(0m, creditLimit.Value - committedLimit);
        return (committedLimit, availableLimit);
    }

    /// <summary>
    /// Para cartões com closingDay/dueDay: valor da próxima fatura e data de vencimento.
    /// Fatura = transações do ciclo + parcelas planejadas do ciclo. Ciclo: (closingDay+1) do mês anterior até closingDay do mês da fatura.
    /// </summary>
    private static async Task<Dictionary<Guid, (decimal CurrentBill, DateOnly DueDate, decimal InstallmentsInCycle)>> GetCurrentBillByAccountAsync(
        NpgsqlConnection connection,
        Guid tenantId,
        Guid? ledgerId,
        DateOnly today,
        CancellationToken cancellationToken)
    {
        var result = new Dictionary<Guid, (decimal, DateOnly, decimal)>();

        string ledgerFilter = ledgerId.HasValue ? " AND a.ledger_id = @ledgerId" : "";
        await using (var cmd = connection.CreateCommand())
        {
            cmd.CommandText = $@"
                SELECT a.id, a.closing_day, a.due_day
                FROM ledger.accounts a
                WHERE a.tenant_id = @tenantId AND a.account_type = 1
                AND a.closing_day IS NOT NULL AND a.due_day IS NOT NULL
                {ledgerFilter}";
            cmd.Parameters.AddWithValue("@tenantId", tenantId);
            if (ledgerId.HasValue)
            {
                cmd.Parameters.AddWithValue("@ledgerId", ledgerId.Value);
            }

            var cards = new List<(Guid Id, int ClosingDay, int DueDay)>();
            await using (var r = await cmd.ExecuteReaderAsync(cancellationToken))
            {
                while (await r.ReadAsync(cancellationToken))
                {
                    cards.Add((r.GetGuid(0), r.GetInt32(1), r.GetInt32(2)));
                }
            }

            if (cards.Count == 0)
            {
                return result;
            }

            foreach (var card in cards)
            {
                (DateOnly dueDate, DateOnly cycleStart, DateOnly cycleEnd) = ComputeBillingCycle(today, card.ClosingDay, card.DueDay);

                decimal txSum = 0m;
                await using (var cmdTx = connection.CreateCommand())
                {
                    cmdTx.CommandText = @"
                        SELECT COALESCE(SUM(t.amount), 0)
                        FROM ledger.transactions t
                        WHERE t.account_id = @accountId AND t.tenant_id = @tenantId
                        AND t.occurred_at_utc::date >= @cycleStart AND t.occurred_at_utc::date <= @cycleEnd";
                    cmdTx.Parameters.AddWithValue("@accountId", card.Id);
                    cmdTx.Parameters.AddWithValue("@tenantId", tenantId);
                    cmdTx.Parameters.AddWithValue("@cycleStart", cycleStart);
                    cmdTx.Parameters.AddWithValue("@cycleEnd", cycleEnd);
                    txSum = (decimal)(await cmdTx.ExecuteScalarAsync(cancellationToken) ?? 0m);
                }

                decimal instSum = 0m;
                await using (var cmdPt = connection.CreateCommand())
                {
                    string ptLedgerFilter = ledgerId.HasValue ? " AND pt.ledger_id = @ledgerId" : "";
                    cmdPt.CommandText = $@"
                        SELECT COALESCE(SUM(pt.amount), 0)
                        FROM ledger.planned_transactions pt
                        INNER JOIN ledger.installment_plans ip ON pt.source_type = 'InstallmentPlan' AND pt.source_id = ip.id AND ip.tenant_id = @tenantId
                        WHERE pt.tenant_id = @tenantId AND pt.status = 'Planned'
                        AND ip.account_id = @accountId
                        AND pt.planned_date >= @cycleStart AND pt.planned_date <= @cycleEnd
                        {ptLedgerFilter}";
                    cmdPt.Parameters.AddWithValue("@accountId", card.Id);
                    cmdPt.Parameters.AddWithValue("@tenantId", tenantId);
                    cmdPt.Parameters.AddWithValue("@cycleStart", cycleStart);
                    cmdPt.Parameters.AddWithValue("@cycleEnd", cycleEnd);
                    if (ledgerId.HasValue)
                    {
                        cmdPt.Parameters.AddWithValue("@ledgerId", ledgerId.Value);
                    }
                    instSum = (decimal)(await cmdPt.ExecuteScalarAsync(cancellationToken) ?? 0m);
                }

                decimal cycleNet = txSum + instSum;
                decimal currentBill = cycleNet < 0 ? -cycleNet : 0m;
                result[card.Id] = (currentBill, dueDate, instSum);
            }
        }

        return result;
    }

    /// <summary>
    /// Calcula data de vencimento da próxima fatura e intervalo do ciclo (compras que entram nela).
    /// Regra: fechamento dia X, vencimento dia Y.
    /// Ciclo = (X+1) do mês anterior até Y do mês da fatura (inclui o dia do vencimento).
    /// Incluir até dueDay porque as parcelas planejadas usam planned_date = dueDay do mês;
    /// uma parcela "da fatura de março" tem planned_date = 20/mar e deve constar nessa fatura.
    /// </summary>
    private static (DateOnly DueDate, DateOnly CycleStart, DateOnly CycleEnd) ComputeBillingCycle(DateOnly today, int closingDay, int dueDay)
    {
        int c = Math.Clamp(closingDay, 1, 31);
        int d = Math.Clamp(dueDay, 1, 31);

        int year = today.Year;
        int month = today.Month;
        if (today.Day > d)
        {
            month++;
            if (month > 12) { month = 1; year++; }
        }
        int day = Math.Min(d, DateTime.DaysInMonth(year, month));
        var dueDate = new DateOnly(year, month, day);

        // Ciclo termina no dueDay (não no closingDay) para incluir parcelas com planned_date no dia do vencimento.
        int cycleEndYear = year;
        int cycleEndMonth = month;
        int cycleEndDay = Math.Min(d, DateTime.DaysInMonth(year, month));
        var cycleEnd = new DateOnly(cycleEndYear, cycleEndMonth, cycleEndDay);

        int cycleStartMonth = month - 1;
        int cycleStartYear = year;
        if (cycleStartMonth < 1) { cycleStartMonth = 12; cycleStartYear--; }
        int cycleStartDay = Math.Min(c + 1, DateTime.DaysInMonth(cycleStartYear, cycleStartMonth));
        var cycleStart = new DateOnly(cycleStartYear, cycleStartMonth, cycleStartDay);

        return (dueDate, cycleStart, cycleEnd);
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
