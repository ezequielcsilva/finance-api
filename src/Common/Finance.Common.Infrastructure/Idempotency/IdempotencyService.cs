using Finance.Common.Application.Caching;
using Finance.Common.Application.Idempotency;

namespace Finance.Common.Infrastructure.Idempotency;

internal sealed class IdempotencyService : IIdempotencyService
{
    private const string KeyPrefix = "idempotency:";
    private static readonly TimeSpan DefaultExpiration = TimeSpan.FromHours(24);

    private readonly ICacheService _cache;

    public IdempotencyService(ICacheService cache)
    {
        _cache = cache;
    }

    public Task<IdempotencyResult<T>?> GetCachedAsync<T>(string key, CancellationToken cancellationToken = default)
        where T : notnull =>
        _cache.GetAsync<IdempotencyResult<T>>(BuildKey(key), cancellationToken);

    public Task SetCachedAsync<T>(string key, IdempotencyResult<T> result, CancellationToken cancellationToken = default)
        where T : notnull =>
        _cache.SetAsync(BuildKey(key), result, DefaultExpiration, cancellationToken);

    private static string BuildKey(string key) => $"{KeyPrefix}{key}";
}
