using System.Data.Common;
using Dapper;
using Finance.Common.Application.Data;
using Finance.Modules.Cash.Application.PocketTransfers;

namespace Finance.Modules.Cash.Infrastructure.PocketTransfers;

internal sealed class CashIdempotencyKeyStore(IDbConnectionFactory dbConnectionFactory) : ICashIdempotencyKeyStore
{
    public async Task<bool> ExistsAsync(Guid tenantId, string key, string scope, CancellationToken cancellationToken = default)
    {
        await using DbConnection connection = await dbConnectionFactory.OpenConnectionAsync();

        const string sql = """
            SELECT EXISTS(
                SELECT 1
                FROM cash.idempotency_keys
                WHERE tenant_id = @TenantId AND key = @Key AND scope = @Scope
            )
            """;

        return await connection.ExecuteScalarAsync<bool>(sql, new { TenantId = tenantId, Key = key, Scope = scope });
    }

    public async Task AddAsync(Guid tenantId, string key, string scope, string responseJson, CancellationToken cancellationToken = default)
    {
        await using DbConnection connection = await dbConnectionFactory.OpenConnectionAsync();

        const string sql = """
            INSERT INTO cash.idempotency_keys(id, tenant_id, key, scope, response_json, created_at_utc)
            VALUES (@Id, @TenantId, @Key, @Scope, @ResponseJson, @CreatedAtUtc)
            """;

        await connection.ExecuteAsync(sql, new
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            Key = key,
            Scope = scope,
            ResponseJson = responseJson,
            CreatedAtUtc = DateTime.UtcNow
        });
    }
}
