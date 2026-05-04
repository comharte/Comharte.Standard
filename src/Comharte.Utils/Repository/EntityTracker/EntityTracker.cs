namespace Comharte.Utils.Repository.EntityTracker;

internal class EntityTracker : IEntityTracker
{
    private readonly DomainDatabaseContext _databaseContext;

    public EntityTracker(DomainDatabaseContext databaseContext)
    {
        _databaseContext = databaseContext;
    }

    private IEnumerable<object> GetEntitiesByState(EntityState state)
    {
        return _databaseContext.ChangeTracker.Entries()
            .Where(e => e.State == state)
            .Select(e => e.Entity);
    }

    public IEnumerable<object> GetCreatedEntities()
        => GetEntitiesByState(EntityState.Added);

    public IEnumerable<object> GetDeletedEntities()
        => GetEntitiesByState(EntityState.Deleted);

    public IEnumerable<object> GetModifiedEntities()
        => GetEntitiesByState(EntityState.Modified);

    public IEnumerable<TEntity> GetEntities<TEntity>() 
        where TEntity : class
        => _databaseContext.ChangeTracker.Entries<TEntity>()
            .Where(e => e.State != EntityState.Unchanged)
            .Select(e => e.Entity);
}