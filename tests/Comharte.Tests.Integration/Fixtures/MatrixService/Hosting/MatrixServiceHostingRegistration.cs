namespace Comharte.Tests.Integration.Fixtures.MatrixService.Hosting;

internal class MatrixServiceHostingRegistration : ServiceRunnerModule
{
    public override void ConfigureRegistrationOptionsBuilders(IServiceRegistrationOptionsBuilders builders, IConfiguration configuration)
    {
        builders.AddOptionsBuilder<EndpointRegistration.Options>(options =>
        {
            options.Endpoints.AddEndpoints(new ZionWarehouseEndpoints());
        }).AddOptionsBuilder<AsyncTransitRegistration.Options>(options =>
        {
            options.AddTransitRouteFromAssembly<MatrixServiceHostingRegistration>();
        });
    }
}