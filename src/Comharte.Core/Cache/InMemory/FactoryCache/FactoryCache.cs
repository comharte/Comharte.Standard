namespace Comharte.Core.Cache.InMemory.FactoryCache;

public class FactoryCache<TComponent, TComponentKey> : IFactoryCache<TComponent, TComponentKey>
    where TComponentKey : notnull
{
    private readonly object _cacheLock = new();

    private readonly Dictionary<TComponentKey, TComponent> _cache = [];

    private readonly FactoryCacheDisposer<TComponent> _disposer;

    private readonly IFactoryCacheComponentBuilder<TComponent, TComponentKey> _builder;

    public FactoryCache(IFactoryCacheComponentBuilder<TComponent, TComponentKey> builder, FactoryCacheOptions options)
    {
        _builder = builder;
        _disposer = new FactoryCacheDisposer<TComponent>(options.CleanUpTaskInterval, options.CancellationToken);
    }

    public IEnumerable<TComponent> Obtain(IEnumerable<TComponentKey> keys)
    {
        foreach (var k in keys)
        {
            yield return Obtain(k);
        }
    }

    public TComponent Obtain(TComponentKey key)
    {
        if (_cache.TryGetValue(key, out var component)
            && _builder.IsValid(component))
        {
            return component;
        }

        lock (_cacheLock)
        {
            if (_cache.TryGetValue(key, out component))
            {
                if (_builder.IsValid(component))
                {
                    return component;
                }

                _cache.Remove(key);
                _disposer.Add(component);
            }

            component = _builder.Create(key);
            _cache[key] = component;
            return component;
        }
    }
}