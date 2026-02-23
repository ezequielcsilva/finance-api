namespace Finance.Common.Application.Idempotency;

public interface IIdempotencyService
{
    Task<IdempotencyResult<T>?> GetCachedAsync<T>(string key, CancellationToken cancellationToken = default)
        where T : notnull;

    Task SetCachedAsync<T>(string key, IdempotencyResult<T> result, CancellationToken cancellationToken = default)
        where T : notnull;
}

public sealed record IdempotencyResult<T>(int StatusCode, T Body)
    where T : notnull;
