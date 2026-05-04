namespace Comharte.Core.Cache.InMemory.FactoryCache;

public interface IFactoryCacheComponentBuilder<TComponent, TComponentKey>
{
    public bool IsValid(TComponent component);

    public TComponent Create(TComponentKey key);
}