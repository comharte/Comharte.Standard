namespace Comharte.Service.Application.Orchestration;

internal interface IIdempotencyOrchestration
{
    bool Check<TResult>([MaybeNullWhen(false)] out TResult value);

    void Save<TResult>(TResult value);
}

internal class IdempotencyOrchestration : IIdempotencyOrchestration
{
    private const string CACHE_KEY_PREFIX = "IdempotencyOrchestration:";

    private readonly IDistributedCache _cache;

    private readonly string _requestCacheKey;

    public IdempotencyOrchestration(IDistributedCache cache, IExecutionContext executionContext)
    {
        _cache = cache;
        _requestCacheKey = $"{CACHE_KEY_PREFIX}{executionContext.Properties.RequestId}";
    }

    public bool Check<TResult>([MaybeNullWhen(false)] out TResult value)
    {
        var cachedValue = _cache.Get(_requestCacheKey);
        if (cachedValue == null)
        {
            value = default;
            return false;
        }

        value = JsonSerializer.Deserialize<TResult>(cachedValue)
            ?? throw new InternalServiceException("Failed to deserialized cached result for idempotency check.");

        return true;
    }

    public void Save<TResult>(TResult value)
    {
        _cache.Set(_requestCacheKey, JsonSerializer.SerializeToUtf8Bytes(value), new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(1)
        });
    }
}