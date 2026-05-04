namespace Comharte.Core.Cache.InMemory.FactoryCache;

public class FactoryCacheOptions
{
    public TimeSpan CleanUpTaskInterval { get; init; }

    public CancellationToken CancellationToken { get; init; }
}