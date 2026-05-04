namespace Comharte.Utils.Repository.Database.QueryBuilders;

public class QuerySelector<TEntity>
    where TEntity : class
{
    private const string DEFAULT_SELECTOR = "Comharte.Host.Infrastructure.Repository.Database";

    private readonly Dictionary<string, Func<DbSet<TEntity>, IQueryable<TEntity>>> _selectors = [];

    private readonly HashSet<string> _noTrackingSelectors = [];

    public QuerySelector<TEntity> Add(string code, Func<DbSet<TEntity>, IQueryable<TEntity>> selector)
    {
        if (_selectors.ContainsKey(code))
        {
            throw new ArgumentException(string.Format("Query selector {0} already exists", code));
        }
        _selectors.Add(code, selector);

        return this;
    }

    public QuerySelector<TEntity> AddDefault(Func<DbSet<TEntity>, IQueryable<TEntity>> selector)
    {
        _selectors.Add(DEFAULT_SELECTOR, selector);
        return this;
    }

    public IQueryable<TEntity> Select(DbSet<TEntity> query, string? selectorName)
    {
        if (string.IsNullOrEmpty(selectorName))
        {
            selectorName = DEFAULT_SELECTOR;
        }

        if (!_selectors.TryGetValue(selectorName, out var selector))
        {
            throw new ArgumentException(string.Format("Query selector {0} not found", selectorName));
        }
        else
        {
            var sqlQuery = selector(query);

            if (_noTrackingSelectors.Contains(selectorName))
            {
                sqlQuery = sqlQuery.AsNoTracking();
            }

            return sqlQuery;
        }
    }
}