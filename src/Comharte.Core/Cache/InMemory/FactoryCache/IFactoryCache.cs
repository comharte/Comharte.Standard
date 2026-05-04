namespace Comharte.Core.Cache.InMemory.FactoryCache;

public interface IFactoryCache<TComponent, TComponentKey> 
    where TComponentKey : notnull
{
    TComponent Obtain(TComponentKey key);

    IEnumerable<TComponent> Obtain(IEnumerable<TComponentKey> keys);
}