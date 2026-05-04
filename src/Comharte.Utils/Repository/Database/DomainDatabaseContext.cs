namespace Comharte.Utils.Repository.Database;

internal class DomainDatabaseContext : DbContext
{
    private readonly DomainDatabaseOptions _options;

    public DomainDatabaseContext(DomainDatabaseOptions options) : base(options.ContextOptions)
    {
        _options = options;
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        foreach (var assembly in _options.EntityConfigurationAssemblies)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(assembly);
        }

        if (!string.IsNullOrEmpty(_options.DefaultSchema))
        {
            modelBuilder.HasDefaultSchema(_options.DefaultSchema);
        }
    }

    public IQueryable<T> Select<T>(string? selector, bool trackEntities)
    where T : class
    {
        var dbSet = Set<T>();
        var querySelector = dbSet.GetSelector();

        return trackEntities
            ? querySelector.Select(dbSet, selector)
            : querySelector.Select(dbSet, selector).AsNoTracking();
    }

    public IQueryable<T> Sort<T>(IQueryable<T> query, Queue<string> sorts)
        where T : class
    {
        var dbSet = Set<T>();
        var querySort = dbSet.GetSort();
        return querySort.Apply(query, sorts);
    }
}