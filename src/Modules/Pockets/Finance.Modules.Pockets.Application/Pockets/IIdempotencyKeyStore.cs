namespace Finance.Modules.Pockets.Application.Pockets;

/// <summary>Armazena chaves de idempotência para deposit/withdraw de pockets. Usado para HTTP retry.</summary>
public interface IIdempotencyKeyStore
{
    Task<string?> GetCachedResponseJsonAsync(string key, string scope, CancellationToken cancellationToken = default);
    void PrepareAdd(string key, string scope, string responseJson);
}
