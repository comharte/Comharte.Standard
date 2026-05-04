namespace Comharte.Utils.Repository.Database;

public static class DbContextExtensions
{
    public static string GetConnectionString(this DbContext dbContext)
    {
        return dbContext.Database.GetDbConnection().ConnectionString;
    }

    public static string GetSchemaQualifiedTableName<TEntity>(this DbContext dbContext)
    {
        var table = dbContext.Model.FindEntityType(typeof(TEntity))?.GetTableName()
            ?? throw new InvalidOperationException($"Table name for {typeof(TEntity).Name} not found.");

        var schema = dbContext.Model.FindEntityType(typeof(TEntity))?.GetSchema()
            ?? throw new InvalidOperationException($"Schema for {typeof(TEntity).Name} not found.");

        return $"[{schema}].[{table}]";
    }
}