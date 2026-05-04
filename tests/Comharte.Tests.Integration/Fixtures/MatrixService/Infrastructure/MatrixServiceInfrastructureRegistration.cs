namespace Comharte.Tests.Integration.Fixtures.MatrixService.Infrastructure;

internal class MatrixServiceInfrastructureRegistration : ServiceRunnerModule
{
    public override async Task ConfigureHost(IHost host, ServiceRegistrationContext context)
    {
        using var scope = host.Services.CreateScope();
        var hostLifetime = scope.ServiceProvider.GetRequiredService<IHostApplicationLifetime>();
        var configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();
        var contextOptions = configuration.CreateDatabaseContextOptions<MatrixDatabaseMigrationContext>();
        var matrixMigrationContext = new MatrixDatabaseMigrationContext(contextOptions);
        await matrixMigrationContext.Database.MigrateAsync(hostLifetime.ApplicationStopping);

        await matrixMigrationContext.Set<ZionWarehouse>().ExecuteDeleteAsync(hostLifetime.ApplicationStopping);
    }

    public override void ConfigureRegistrationOptionsBuilders(IServiceRegistrationOptionsBuilders builders, IConfiguration configuration)
    {
        builders.AddOptionsBuilder<RepositoryRegistration.Options>(options =>
        {
            options.AddEntityConfigurationAssembly<MatrixServiceInfrastructureRegistration>();
        });
    }
}