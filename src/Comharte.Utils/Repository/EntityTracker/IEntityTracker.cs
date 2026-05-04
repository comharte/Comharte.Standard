namespace Comharte.Utils.Repository.EntityTracker;

public interface IEntityTracker
{
    public IEnumerable<object> GetCreatedEntities();

    public IEnumerable<object> GetModifiedEntities();

    public IEnumerable<object> GetDeletedEntities();

    public IEnumerable<TEntity> GetEntities<TEntity>()
        where TEntity : class;
}