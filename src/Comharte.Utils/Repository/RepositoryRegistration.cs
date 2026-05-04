namespace Comharte.Utils.Repository;

public static class RepositoryRegistration
{
    public class Options
    {
        public Options(Action<Options>? configure = null)
        {
            EnableEventOutboxMigration = true;
            RemoveEventOutboxMessageOnSuccess = true;
            configure?.Invoke(this);
        }

        public void AddEntityConfigurationAssemblies(params Assembly[] assemblies)
        {
            foreach (var assembly in assemblies)
            {
                EntityConfigurationAssemblies.Add(assembly);
            }
        }

        public void AddEntityConfigurationAssembly<TTypeFromAssembly>()
            => AddEntityConfigurationAssemblies(typeof(TTypeFromAssembly).Assembly);

        public bool EnableEventOutboxMigration { get; set; }

        public bool RemoveEventOutboxMessageOnSuccess { get; set; }

        internal HashSet<Assembly> EntityConfigurationAssemblies { get; } = [];
    }

    public static async Task UseRepository(this IHost host)
    {
        using var scope = host.Services.CreateScope();
        var applicationLifetime = scope.ServiceProvider.GetRequiredService<IHostApplicationLifetime>();
        var eventOutboxContext = scope.ServiceProvider.GetRequiredService<EventOutboxMigrationContext>();
        await eventOutboxContext.Database.MigrateAsync(applicationLifetime.ApplicationStopping);
    }

    public static IServiceCollection AddRepository(this IServiceCollection services, IConfiguration configuration, Action<Options>? configureOptions)
    {
        var options = new Options(configureOptions);

        services.ThrowIfRegistered<DomainDatabaseContext>()
        .AddEntityTracker()
        .AddEvents(configuration, options)
        .AddStorageGateway()
        .AddScoped(typeof(IRepository<>), typeof(Repository<>))
        .AddDatabase(configuration, options);

        return services;
    }

    public static DbContextOptions<TContext> CreateDatabaseContextOptions<TContext>(this IConfiguration configuration)
        where TContext : DbContext
        => configuration.CreateDbContextOptions<TContext>(DomainDatabaseOptions.DEFAULT_CONNECTION_STRING_KEY, DomainDatabaseOptions.DEFAULT_COMMAND_TIMEOUT_SECONDS);

    private static IServiceCollection AddDatabase(this IServiceCollection services, IConfiguration configuration, Options options)
    {
        var contextOptions = configuration.CreateDatabaseContextOptions<DomainDatabaseContext>();
        var domainDatabaseOptions = new DomainDatabaseOptions(contextOptions, options.EntityConfigurationAssemblies);

        services.AddScoped<DomainDatabaseContext>()
            .AddSingleton(domainDatabaseOptions);

        return services;
    }

    private static IServiceCollection AddEntityTracker(this IServiceCollection services)
        => services.AddScoped<IEntityTracker, EntityTracker.EntityTracker>();

    private static IServiceCollection AddEvents(this IServiceCollection services, IConfiguration configuration, Options options)
    {
        var contextOptions = configuration.CreateDbContextOptions<EventOutboxMigrationContext>(DomainDatabaseOptions.DEFAULT_CONNECTION_STRING_KEY, DomainDatabaseOptions.DEFAULT_COMMAND_TIMEOUT_SECONDS);
        var outboxOptions = new EventOutboxOptions()
        {
            RemoveEntryOnSuccess = options.RemoveEventOutboxMessageOnSuccess
        };

        options.AddEntityConfigurationAssembly<EventOutboxMigrationContext>();

        services.AddScoped<EventOutboxMigrationContext>()
            .AddSingleton(contextOptions)
            .AddSingleton(outboxOptions)
            .AddScoped<IEventOutboxRepository, EventOutboxRepository>();

        return services;
    }

    private static IServiceCollection AddStorageGateway(this IServiceCollection services)
        => services.AddScoped<IStorageGateway, StorageGateway.StorageGateway>();
}