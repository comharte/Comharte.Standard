namespace Comharte.Utils.Repository.Database;

public static class DbContextOptionsBuilderExtensions
{
    public static DbContextOptions<TContext> CreateDbContextOptions<TContext>(string? connectionString, TimeSpan timeout)
        where TContext : DbContext
    {
        var timeoutInSeconds = timeout.TotalSeconds;

        if (string.IsNullOrEmpty(connectionString))
        {
            throw new ArgumentNullException(nameof(connectionString));
        }

        if (timeoutInSeconds < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(timeout), "Timeout must be greater than 1 second.");
        }

        var optionsBuilder = new DbContextOptionsBuilder<TContext>();

        optionsBuilder.UseSqlServer(connectionString, sqlOptions =>
        {
            sqlOptions.CommandTimeout((int)timeoutInSeconds);
        });

        return optionsBuilder.Options;
    }

    public static DbContextOptions<TContext> CreateDbContextOptions<TContext>(this IConfiguration configuration, string connectionStringKey, TimeSpan timeout)
        where TContext : DbContext
    {
        var connectionString = configuration.GetConnectionString(connectionStringKey)
            ?? configuration.BuildConnectionString(connectionStringKey);

        return CreateDbContextOptions<TContext>(connectionString, timeout);
    }

    private static string BuildConnectionString(this IConfiguration configuration, string connectionStringKey)
    {
        if (!configuration.TryGetSectionValue<ConnectionStringBuilderConfiguration>(out var csbConfig)
            || !csbConfig.TryGetValue(connectionStringKey, out var parameters))
        {
            return string.Empty;
        }

        return $"Server={parameters.Server};Database={parameters.Database};Authentication=Active Directory Default;Encrypt=True;TrustServerCertificate=False;";
    }
}