namespace Comharte.Utils.Repository;

public record RepositoryQuery<TEntity>
    where TEntity : class
{
    public RepositoryQuery(bool trackEntities = true)
    {
        TrackEntities = trackEntities;
    }

    public string? Selector { get; init; }

    public Expression<Func<TEntity, bool>>? Where { get; init; }

    public int? Page { get; init; }

    public int? PageSize { get; init; }

    public Queue<string>? Sorts { get; init; }

    public bool TrackEntities { get; private set; }
}

public record RepositoryQueryView<TEntity> : RepositoryQuery<TEntity>
    where TEntity : class
{
    public RepositoryQueryView()
    : base(trackEntities: false)
    {
    }
}