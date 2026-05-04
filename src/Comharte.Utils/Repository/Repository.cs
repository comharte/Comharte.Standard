namespace Comharte.Utils.Repository;

internal class Repository<TEntity> : IRepository<TEntity>
    where TEntity : class
{
    private readonly DomainDatabaseContext _databaseContext;

    private readonly IExecutionContext _executionContext;

    public Repository(DomainDatabaseContext databaseContext, IExecutionContext executionContext)
    {
        _databaseContext = databaseContext;
        _executionContext = executionContext;
    }

    private IQueryable<TEntity> BuildQuery(RepositoryQuery<TEntity> query)
    {
        var sqlQuery = _databaseContext.Select<TEntity>(query.Selector, query.TrackEntities);

        if (query.Where != null)
        {
            sqlQuery = sqlQuery.Where(query.Where);
        }

        if (query.Sorts != null && query.Sorts.Count > 0)
        {
            sqlQuery = _databaseContext.Sort(sqlQuery, query.Sorts);
        }

        if (query.Page.HasValue
            && query.Page > 0
            && query.PageSize.HasValue
            && query.PageSize > 0)
        {
            sqlQuery = sqlQuery.Skip((query.Page.Value - 1) * query.PageSize.Value).Take(query.PageSize.Value);
        }

        return sqlQuery;
    }

    public async Task<int> SaveChanges()
        => await _databaseContext.SaveChangesAsync(_executionContext.CancellationToken);

    public void Add(TEntity entity)
        => _databaseContext.Add(entity);

    public void Add(IEnumerable<TEntity> entities)
        => _databaseContext.AddRange(entities);

    public async Task<List<TEntity>> List(RepositoryQuery<TEntity> query)
        => await BuildQuery(query).ToListAsync(_executionContext.CancellationToken);

    public async Task<TEntity> Single(RepositoryQuery<TEntity> query)
        => await BuildQuery(query).SingleAsync(_executionContext.CancellationToken);

    public async Task<TEntity?> SingleOrDefault(RepositoryQuery<TEntity> query)
        => await BuildQuery(query).SingleOrDefaultAsync(_executionContext.CancellationToken);

    public async Task<TEntity> First(RepositoryQuery<TEntity> query)
        => await BuildQuery(query).FirstAsync(_executionContext.CancellationToken);

    public async Task<TEntity?> FirstOrDefault(RepositoryQuery<TEntity> query)
        => await BuildQuery(query).FirstOrDefaultAsync(_executionContext.CancellationToken);

    public async Task<bool> Exists(RepositoryQuery<TEntity> query)
        => await BuildQuery(query).AnyAsync(_executionContext.CancellationToken);
}