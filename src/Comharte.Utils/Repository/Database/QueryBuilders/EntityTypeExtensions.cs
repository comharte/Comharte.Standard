namespace Comharte.Utils.Repository.Database.QueryBuilders;

public static class EntityTypeExtensions
{
    public static EntityTypeBuilder<TEntity> HasSelector<TEntity>(this EntityTypeBuilder<TEntity> builder,
        Func<DbSet<TEntity>, IQueryable<TEntity>> selector,
        string selectorName)
        where TEntity : class
    {
        QueryBuilderDefinition.AddSelector(builder.Metadata, selector, selectorName);
        return builder;
    }

    public static EntityTypeBuilder<TEntity> HasDefaultSelector<TEntity>(this EntityTypeBuilder<TEntity> builder,
        Func<DbSet<TEntity>, IQueryable<TEntity>> selector,
        bool asNoTracking = false)
        where TEntity : class
        => builder.HasSelector(selector, string.Empty);

    public static EntityTypeBuilder<TEntity> HasSort<TEntity, TKey>(this EntityTypeBuilder<TEntity> builder, Expression<Func<TEntity, TKey>> expression, string code)
        where TEntity : class
    {
        QueryBuilderDefinition.AddSort(builder.Metadata, expression, code);
        return builder;
    }

    public static EntityTypeBuilder<TEntity> HasSort<TEntity, TKey>(this EntityTypeBuilder<TEntity> builder, Expression<Func<TEntity, TKey>> expression)
        where TEntity : class
    {
        var property = builder.Property(expression);
        return builder.HasSort(expression, property.Metadata.Name);
    }

    public static QuerySort<TEntity> GetSort<TEntity>(this DbSet<TEntity> dbSet)
        where TEntity : class
        => QueryBuilderDefinition.GetSortOrDefault<TEntity>(dbSet.EntityType);

    public static QuerySelector<TEntity> GetSelector<TEntity>(this DbSet<TEntity> dbSet)
        where TEntity : class
        => QueryBuilderDefinition.GetSelectorOrDefault<TEntity>(dbSet.EntityType);
}