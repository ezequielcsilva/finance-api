using Finance.Modules.Ledgers.Application.Accounts.GetAccounts;
using Finance.Modules.Ledgers.Domain;
using Microsoft.Extensions.Configuration;
using Npgsql;

namespace Finance.Modules.Ledgers.Infrastructure.Accounts;

internal sealed class AccountWithBalanceReader : IAccountWithBalanceReader
{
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
            results.Add(new AccountWithBalanceDto(
                reader.GetGuid(0),
                reader.GetGuid(1),
                reader.GetString(2),
                reader.GetString(3),
                await reader.IsDBNullAsync(4, cancellationToken) ? null : reader.GetGuid(4),
                await reader.IsDBNullAsync(5, cancellationToken) ? null : reader.GetString(5),
                await reader.IsDBNullAsync(6, cancellationToken) ? null : reader.GetString(6),
                (AccountType)reader.GetInt32(7),
                reader.GetDecimal(8),
                await reader.IsDBNullAsync(9, cancellationToken) ? null : reader.GetInt32(9),
                await reader.IsDBNullAsync(10, cancellationToken) ? null : reader.GetInt32(10),
                await reader.IsDBNullAsync(11, cancellationToken) ? null : reader.GetDecimal(11)));
        }

        return results;
    }
}
