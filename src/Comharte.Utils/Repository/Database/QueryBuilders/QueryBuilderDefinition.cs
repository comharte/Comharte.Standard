namespace Comharte.Utils.Repository.Database.QueryBuilders;

internal static class QueryBuilderDefinition
{
    private const string QUERY_SORT_ANNOTATION_KEY = "Custom:Comharte.Host.Infrastructure.Repository.Database.QueryBuilders.QuerySort";

    private const string QUERY_SELECTOR_ANNOTATION_KEY = "Custom:Comharte.Host.Infrastructure.Repository.Database.QueryBuilders.QuerySelector";

    private static readonly Dictionary<Guid, object> _queryBuilders = [];

    private static TBuilder? GetQueryBuilder<TEntity, TBuilder>(Func<string, IAnnotation?> findAnnotation, string annotationKey)
        where TBuilder : class
    {
        var annotation = findAnnotation(annotationKey);

        return (annotation != null
            && annotation.Value != null
            && Guid.TryParse(annotation.Value.ToString(), out var annotationId)
            && _queryBuilders.TryGetValue(annotationId, out var builderObject)
            && builderObject is TBuilder builder)
            ? builder
            : null;
    }

    private static TBuilder SetQueryBuilder<TEntity, TBuilder>(IMutableEntityType metadata, string annotationKey, TBuilder builder)
        where TBuilder : class
    {
        var builderId = Guid.NewGuid();
        _queryBuilders[builderId] = builder;
        metadata.AddAnnotation(annotationKey, builderId);
        return builder;
    }

    public static void AddSelector<TEntity>(this IMutableEntityType metadata, Func<DbSet<TEntity>, IQueryable<TEntity>> selector, string selectorName)
        where TEntity : class
    {
        var selectorBuilder = GetQueryBuilder<TEntity, QuerySelector<TEntity>>(metadata.FindAnnotation, QUERY_SELECTOR_ANNOTATION_KEY)
            ?? SetQueryBuilder<TEntity, QuerySelector<TEntity>>(metadata, QUERY_SELECTOR_ANNOTATION_KEY, new QuerySelector<TEntity>());

        if (string.IsNullOrWhiteSpace(selectorName))
        {
            selectorBuilder.AddDefault(selector);
        }
        else
        {
            selectorBuilder.Add(selectorName, selector);
        }
    }

    public static void AddSort<TEntity, TKey>(this IMutableEntityType metadata, Expression<Func<TEntity, TKey>> expression, string code)
    {
        var sortBuilder = GetQueryBuilder<TEntity, QuerySort<TEntity>>(metadata.FindAnnotation, QUERY_SORT_ANNOTATION_KEY)
            ?? SetQueryBuilder<TEntity, QuerySort<TEntity>>(metadata, QUERY_SORT_ANNOTATION_KEY, new QuerySort<TEntity>());

        sortBuilder.Add(code, expression);
    }

    public static QuerySelector<TEntity> GetSelectorOrDefault<TEntity>(this IEntityType entityType)
        where TEntity : class
    {
        return GetQueryBuilder<TEntity, QuerySelector<TEntity>>(entityType.FindAnnotation, QUERY_SELECTOR_ANNOTATION_KEY) ?? new QuerySelector<TEntity>();
    }

    public static QuerySort<TEntity> GetSortOrDefault<TEntity>(this IEntityType entityType)
        where TEntity : class
    {
        return GetQueryBuilder<TEntity, QuerySort<TEntity>>(entityType.FindAnnotation, QUERY_SORT_ANNOTATION_KEY) ?? new QuerySort<TEntity>();
    }
}