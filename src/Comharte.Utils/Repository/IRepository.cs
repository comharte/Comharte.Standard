namespace Comharte.Utils.Repository;

public interface IRepository<TEntity>
    where TEntity : class

{
    public void Add(TEntity entity);

    public void Add(IEnumerable<TEntity> entities);

    public Task<List<TEntity>> List(RepositoryQuery<TEntity> query);

    public Task<TEntity> Single(RepositoryQuery<TEntity> query);

    public Task<TEntity?> SingleOrDefault(RepositoryQuery<TEntity> query);

    public Task<TEntity> First(RepositoryQuery<TEntity> query);

    public Task<TEntity?> FirstOrDefault(RepositoryQuery<TEntity> query);

    public Task<bool> Exists(RepositoryQuery<TEntity> query);

    public Task<int> SaveChanges();
}