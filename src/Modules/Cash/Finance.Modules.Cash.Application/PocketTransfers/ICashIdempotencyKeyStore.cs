namespace Finance.Modules.Cash.Application.PocketTransfers;

/// <summary>Idempotência para consumidor de DepositRequested/WithdrawRequested. Evita criar transações duplicadas.</summary>
public interface ICashIdempotencyKeyStore
{
    Task<bool> ExistsAsync(Guid tenantId, string key, string scope, CancellationToken cancellationToken = default);
    Task AddAsync(Guid tenantId, string key, string scope, string responseJson, CancellationToken cancellationToken = default);
}
