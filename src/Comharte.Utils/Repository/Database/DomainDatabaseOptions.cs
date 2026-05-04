namespace Comharte.Utils.Repository.Database;

internal class DomainDatabaseOptions
{
    public const string DEFAULT_CONNECTION_STRING_KEY = "Domain";

    public static TimeSpan DEFAULT_COMMAND_TIMEOUT_SECONDS = TimeSpan.FromSeconds(30);

    private readonly DbContextOptions<DomainDatabaseContext> _contextOptions;

    private readonly IReadOnlyCollection<Assembly> _entityConfigurationAssemblies;

    private readonly string? _defaultSchema;

    public DomainDatabaseOptions(DbContextOptions<DomainDatabaseContext> contextOptions,
        IEnumerable<Assembly> entityConfigurationAssemblies,
        string? defaultSchema = null)
    {
        _contextOptions = contextOptions;
        _entityConfigurationAssemblies = [.. entityConfigurationAssemblies];
        _defaultSchema = defaultSchema;
    }

    public DbContextOptions<DomainDatabaseContext> ContextOptions => _contextOptions;

    public IReadOnlyCollection<Assembly> EntityConfigurationAssemblies => _entityConfigurationAssemblies;

    public string? DefaultSchema => _defaultSchema;
}