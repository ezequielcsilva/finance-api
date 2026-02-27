using Finance.Modules.Ledgers.Application.Accounts.GetAccounts;
using Microsoft.Extensions.Configuration;
using Npgsql;

namespace Finance.Modules.Ledgers.Infrastructure.Accounts;

internal sealed class AccountBalanceReader : IAccountBalanceReader
{
    private readonly string _connectionString;

    public AccountBalanceReader(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("Database")
            ?? throw new InvalidOperationException("Database connection string is required");
    }

    public async Task<IReadOnlyDictionary<Guid, (Guid LedgerId, decimal Balance)>> ReadAsync(
        Guid tenantId,
        IEnumerable<Guid> accountIds,
        CancellationToken cancellationToken = default)
    {
        Guid[] ids = accountIds.Distinct().ToArray();
        if (ids.Length == 0)
        {
            return new Dictionary<Guid, (Guid LedgerId, decimal Balance)>();
        }

        await using var connection = new NpgsqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);

        await using NpgsqlCommand cmd = connection.CreateCommand();
        cmd.CommandText = @"
            SELECT a.id, a.ledger_id, COALESCE(SUM(t.amount), 0) AS balance
            FROM ledger.accounts a
            LEFT JOIN ledger.transactions t ON t.account_id = a.id AND t.tenant_id = a.tenant_id
            WHERE a.tenant_id = @tenantId AND a.id = ANY(@accountIds)
            GROUP BY a.id, a.ledger_id";
        cmd.Parameters.AddWithValue("@tenantId", tenantId);
        cmd.Parameters.AddWithValue("@accountIds", ids);

        var result = new Dictionary<Guid, (Guid LedgerId, decimal Balance)>();
        await using NpgsqlDataReader reader = await cmd.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            result[reader.GetGuid(0)] = (reader.GetGuid(1), reader.GetDecimal(2));
        }

        return result;
    }
}
