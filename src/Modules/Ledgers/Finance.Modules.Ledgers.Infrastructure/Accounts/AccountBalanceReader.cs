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

        var connection = new NpgsqlConnection(_connectionString);
        try
        {
            await connection.OpenAsync(cancellationToken).ConfigureAwait(false);

            using NpgsqlCommand cmd = connection.CreateCommand();
            cmd.CommandText = @"
            SELECT a.id, a.ledger_id, COALESCE(SUM(t.amount), 0) AS balance
            FROM ledger.accounts a
            LEFT JOIN ledger.transactions t ON t.account_id = a.id AND t.tenant_id = a.tenant_id
            WHERE a.tenant_id = @tenantId AND a.id = ANY(@accountIds)
            GROUP BY a.id, a.ledger_id";
            cmd.Parameters.AddWithValue("@tenantId", tenantId);
            cmd.Parameters.AddWithValue("@accountIds", ids);

            var result = new Dictionary<Guid, (Guid LedgerId, decimal Balance)>();
            var reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
            try
            {
                while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
                {
                    result[reader.GetGuid(0)] = (reader.GetGuid(1), reader.GetDecimal(2));
                }
            }
            finally
            {
                await reader.DisposeAsync().ConfigureAwait(false);
            }

            return result;
        }
        finally
        {
            await connection.DisposeAsync().ConfigureAwait(false);
        }
    }
}
