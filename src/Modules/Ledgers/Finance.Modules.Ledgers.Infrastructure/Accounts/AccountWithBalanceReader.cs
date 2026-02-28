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
        var connection = new NpgsqlConnection(_connectionString);
        try
        {
            await connection.OpenAsync(cancellationToken).ConfigureAwait(false);

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var endDate = today.AddDays(ProjectionHorizonDays);

            Dictionary<Guid, decimal> plannedImpactByAccount = await GetPlannedImpactByAccountAsync(
                connection, tenantId, ledgerId, today, endDate, cancellationToken)
                .ConfigureAwait(false);

            Dictionary<Guid, decimal> futurePlannedChargesByAccount = await GetTotalFuturePlannedChargesByAccountAsync(
                connection, tenantId, ledgerId, cancellationToken)
                .ConfigureAwait(false);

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

        using NpgsqlCommand cmd = connection.CreateCommand();
        cmd.CommandText = sql;
        cmd.Parameters.AddWithValue("@tenantId", tenantId);
        if (ledgerId.HasValue)
        {
            cmd.Parameters.AddWithValue("@ledgerId", ledgerId.Value);
        }

            Dictionary<Guid, (decimal CurrentBill, DateOnly DueDate, decimal InstallmentsInCycle)> currentBillByAccount = await GetCurrentBillByAccountAsync(
                connection, tenantId, ledgerId, today, cancellationToken)
                .ConfigureAwait(false);

        List<AccountWithBalanceDto> results = [];
        NpgsqlDataReader reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
            {
                Guid accountId = reader.GetGuid(0);
                var accountType = (AccountType)reader.GetInt32(7);
                decimal balance = reader.GetDecimal(8);
                decimal plannedImpact = plannedImpactByAccount.GetValueOrDefault(accountId, 0m);
                decimal? balanceProjected = accountType == AccountType.CreditCard
                    ? null
                    : balance + plannedImpact;
                decimal? creditLimit = await reader.IsDBNullAsync(11, cancellationToken).ConfigureAwait(false) ? null : reader.GetDecimal(11);

                decimal futurePlannedCharges = futurePlannedChargesByAccount.GetValueOrDefault(accountId, 0m);
                var (currentBill, currentBillDueDate, plannedChargesInCycle) = currentBillByAccount.GetValueOrDefault(
                    accountId, (0m, default, 0m));
                (decimal? committedLimit, decimal? availableLimit) = ComputeCreditCardLimitFields(
                    accountType, creditLimit, currentBill, futurePlannedCharges, plannedChargesInCycle);

                decimal? dtoCurrentBill = accountType == AccountType.CreditCard ? currentBill : null;
                DateOnly? dtoCurrentBillDueDate = accountType == AccountType.CreditCard && currentBillDueDate != default ? currentBillDueDate : null;

                results.Add(new AccountWithBalanceDto(
                    accountId,
                    reader.GetGuid(1),
                    reader.GetString(2),
                    reader.GetString(3),
                    await reader.IsDBNullAsync(4, cancellationToken).ConfigureAwait(false) ? null : reader.GetGuid(4),
                    await reader.IsDBNullAsync(5, cancellationToken).ConfigureAwait(false) ? null : reader.GetString(5),
                    await reader.IsDBNullAsync(6, cancellationToken).ConfigureAwait(false) ? null : reader.GetString(6),
                    accountType,
                    balance,
                    balanceProjected,
                    await reader.IsDBNullAsync(9, cancellationToken).ConfigureAwait(false) ? null : reader.GetInt32(9),
                    await reader.IsDBNullAsync(10, cancellationToken).ConfigureAwait(false) ? null : reader.GetInt32(10),
                    creditLimit,
                    dtoCurrentBill,
                    dtoCurrentBillDueDate,
                    committedLimit,
                    availableLimit));
            }
        }
        finally
        {
            await reader.DisposeAsync().ConfigureAwait(false);
        }

            return results;
        }
        finally
        {
            await connection.DisposeAsync().ConfigureAwait(false);
        }
    }

    /// <summary>
    /// Para cartão de crédito: limite comprometido (fatura atual + cobranças planejadas de ciclos futuros) e limite disponível.
    /// currentBill já inclui transações + InstallmentPlan + Bill do ciclo atual; totalFuturePlannedCharges inclui InstallmentPlan + Bill de todos os períodos.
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
    /// Fatura = transações do ciclo + parcelas planejadas do ciclo (InstallmentPlan + Bill). Ciclo: (closingDay+1) do mês anterior até dueDay do mês da fatura.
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
        using (var cmd = connection.CreateCommand())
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
            var r = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
            try
            {
                while (await r.ReadAsync(cancellationToken).ConfigureAwait(false))
                {
                    cards.Add((r.GetGuid(0), r.GetInt32(1), r.GetInt32(2)));
                }
            }
            finally
            {
                await r.DisposeAsync().ConfigureAwait(false);
            }

            if (cards.Count == 0)
            {
                return result;
            }

            foreach (var card in cards)
            {
                (DateOnly dueDate, DateOnly cycleStart, DateOnly cycleEnd) = BillingCycleCalculator.Compute(today, card.ClosingDay, card.DueDay);

                decimal txSum = 0m;
                using (var cmdTx = connection.CreateCommand())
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
                    txSum = (decimal)(await cmdTx.ExecuteScalarAsync(cancellationToken).ConfigureAwait(false) ?? 0m);
                }

                decimal instSum = 0m;
                using (var cmdPt = connection.CreateCommand())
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
                    instSum = (decimal)(await cmdPt.ExecuteScalarAsync(cancellationToken).ConfigureAwait(false) ?? 0m);
                }

                decimal billSum = 0m;
                using (var cmdBill = connection.CreateCommand())
                {
                    string ptLedgerFilter = ledgerId.HasValue ? " AND pt.ledger_id = @ledgerId" : "";
                    cmdBill.CommandText = $@"
                        SELECT COALESCE(SUM(pt.amount), 0)
                        FROM ledger.planned_transactions pt
                        INNER JOIN ledger.bills b ON pt.source_type = 'Bill' AND pt.source_id = b.id AND b.tenant_id = @tenantId
                        WHERE pt.tenant_id = @tenantId AND pt.status = 'Planned'
                        AND b.payment_account_id = @accountId
                        AND pt.planned_date >= @cycleStart AND pt.planned_date <= @cycleEnd
                        {ptLedgerFilter}";
                    cmdBill.Parameters.AddWithValue("@accountId", card.Id);
                    cmdBill.Parameters.AddWithValue("@tenantId", tenantId);
                    cmdBill.Parameters.AddWithValue("@cycleStart", cycleStart);
                    cmdBill.Parameters.AddWithValue("@cycleEnd", cycleEnd);
                    if (ledgerId.HasValue)
                    {
                        cmdBill.Parameters.AddWithValue("@ledgerId", ledgerId.Value);
                    }
                    billSum = (decimal)(await cmdBill.ExecuteScalarAsync(cancellationToken).ConfigureAwait(false) ?? 0m);
                }

                decimal billPaymentSum = 0m;
                using (var cmdBillPay = connection.CreateCommand())
                {
                    string ptLedgerFilter = ledgerId.HasValue ? " AND pt.ledger_id = @ledgerId" : "";
                    cmdBillPay.CommandText = $@"
                        SELECT COALESCE(SUM(pt.amount), 0)
                        FROM ledger.planned_transactions pt
                        INNER JOIN ledger.bill_payments bp ON pt.source_type = 'BillPayment' AND pt.source_id = bp.id AND bp.tenant_id = @tenantId
                        WHERE pt.tenant_id = @tenantId AND pt.status = 'Planned'
                        AND bp.account_id = @accountId
                        AND pt.planned_date >= @cycleStart AND pt.planned_date <= @cycleEnd
                        {ptLedgerFilter}";
                    cmdBillPay.Parameters.AddWithValue("@accountId", card.Id);
                    cmdBillPay.Parameters.AddWithValue("@tenantId", tenantId);
                    cmdBillPay.Parameters.AddWithValue("@cycleStart", cycleStart);
                    cmdBillPay.Parameters.AddWithValue("@cycleEnd", cycleEnd);
                    if (ledgerId.HasValue)
                    {
                        cmdBillPay.Parameters.AddWithValue("@ledgerId", ledgerId.Value);
                    }
                    billPaymentSum = (decimal)(await cmdBillPay.ExecuteScalarAsync(cancellationToken).ConfigureAwait(false) ?? 0m);
                }

                decimal cycleNet = txSum + instSum + billSum + billPaymentSum;
                decimal currentBill = cycleNet < 0 ? -cycleNet : 0m;
                decimal plannedChargesInCycle = instSum + billSum + billPaymentSum;
                result[card.Id] = (currentBill, dueDate, plannedChargesInCycle);
            }
        }

        return result;
    }

    /// <summary>
    /// Soma de todas as cobranças planejadas futuras (InstallmentPlan + Bill) por conta de cartão.
    /// Valores são negativos (débito no cartão). Usado para limite comprometido do cartão.
    /// </summary>
    private static async Task<Dictionary<Guid, decimal>> GetTotalFuturePlannedChargesByAccountAsync(
        NpgsqlConnection connection,
        Guid tenantId,
        Guid? ledgerId,
        CancellationToken cancellationToken)
    {
        var result = new Dictionary<Guid, decimal>();

        string ledgerFilter = ledgerId.HasValue
            ? " AND pt.ledger_id = @ledgerId"
            : "";

        using var cmd = connection.CreateCommand();
        cmd.CommandText = $@"
            SELECT account_id, SUM(amount) FROM (
                SELECT ip.account_id, pt.amount
                FROM ledger.planned_transactions pt
                INNER JOIN ledger.installment_plans ip ON pt.source_type = 'InstallmentPlan' AND pt.source_id = ip.id AND ip.tenant_id = @tenantId
                WHERE pt.tenant_id = @tenantId AND pt.status = 'Planned' {ledgerFilter}
                UNION ALL
                SELECT b.payment_account_id, pt.amount
                FROM ledger.planned_transactions pt
                INNER JOIN ledger.bills b ON pt.source_type = 'Bill' AND pt.source_id = b.id AND b.tenant_id = @tenantId
                WHERE pt.tenant_id = @tenantId AND pt.status = 'Planned' {ledgerFilter}
                UNION ALL
                SELECT bp.account_id, pt.amount
                FROM ledger.planned_transactions pt
                INNER JOIN ledger.bill_payments bp ON pt.source_type = 'BillPayment' AND pt.source_id = bp.id AND bp.tenant_id = @tenantId
                WHERE pt.tenant_id = @tenantId AND pt.status = 'Planned' {ledgerFilter}
            ) sub
            GROUP BY account_id";
        cmd.Parameters.AddWithValue("@tenantId", tenantId);
        if (ledgerId.HasValue)
        {
            cmd.Parameters.AddWithValue("@ledgerId", ledgerId.Value);
        }

        var reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
            {
                result[reader.GetGuid(0)] = reader.GetDecimal(1);
            }
        }
        finally
        {
            await reader.DisposeAsync().ConfigureAwait(false);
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

        using var cmd = connection.CreateCommand();
        cmd.CommandText = $@"
            SELECT COALESCE(b.payment_account_id, bp.account_id, ip.account_id, g.reserve_account_id) AS account_id, pt.amount
            FROM ledger.planned_transactions pt
            LEFT JOIN ledger.bills b ON pt.source_type = 'Bill' AND pt.source_id = b.id AND b.tenant_id = @tenantId
            LEFT JOIN ledger.bill_payments bp ON pt.source_type = 'BillPayment' AND pt.source_id = bp.id AND bp.tenant_id = @tenantId
            LEFT JOIN ledger.installment_plans ip ON pt.source_type = 'InstallmentPlan' AND pt.source_id = ip.id AND ip.tenant_id = @tenantId
            LEFT JOIN ledger.goals g ON pt.source_type = 'Goal' AND pt.source_id = g.id AND g.tenant_id = @tenantId
            WHERE pt.tenant_id = @tenantId
            AND pt.planned_date >= @startDate
            AND pt.planned_date <= @endDate
            AND pt.status = 'Planned'
            AND (b.payment_account_id IS NOT NULL OR bp.account_id IS NOT NULL OR ip.account_id IS NOT NULL OR g.reserve_account_id IS NOT NULL)
            {ledgerFilter}";
        cmd.Parameters.AddWithValue("@tenantId", tenantId);
        cmd.Parameters.AddWithValue("@startDate", startDate);
        cmd.Parameters.AddWithValue("@endDate", endDate);
        if (ledgerId.HasValue)
        {
            cmd.Parameters.AddWithValue("@ledgerId", ledgerId.Value);
        }

        var reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
            {
                Guid accountId = reader.GetGuid(0);
                decimal amount = reader.GetDecimal(1);
                if (!impact.TryGetValue(accountId, out decimal current))
                {
                    current = 0m;
                }
                impact[accountId] = current + amount;
            }
        }
        finally
        {
            await reader.DisposeAsync().ConfigureAwait(false);
        }

        return impact;
    }
}
