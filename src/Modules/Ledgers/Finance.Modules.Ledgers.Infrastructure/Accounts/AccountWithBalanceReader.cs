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
            SELECT a.id, a.ledger_id, a.name, a.account_number, a.account_type,
                COALESCE(SUM(t.amount), 0) as balance,
                a.closing_day, a.due_day, a.credit_limit
            FROM ledger.accounts a
            LEFT JOIN ledger.transactions t ON t.account_id = a.id AND t.tenant_id = a.tenant_id
            WHERE a.tenant_id = @tenantId";

        string sql = ledgerId.HasValue
            ? baseSql + " AND a.ledger_id = @ledgerId"
            : baseSql;

        sql += " GROUP BY a.id, a.ledger_id, a.name, a.account_number, a.account_type, a.closing_day, a.due_day, a.credit_limit ORDER BY a.name";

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
                (AccountType)reader.GetInt32(4),
                reader.GetDecimal(5),
                await reader.IsDBNullAsync(6, cancellationToken) ? null : reader.GetInt32(6),
                await reader.IsDBNullAsync(7, cancellationToken) ? null : reader.GetInt32(7),
                await reader.IsDBNullAsync(8, cancellationToken) ? null : reader.GetDecimal(8)));
        }

        return results;
    }
}
