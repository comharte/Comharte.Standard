namespace Comharte.Tests.Integration.Fixtures.MatrixService.Application;

internal class MatrixServiceApplicationRegistration : ServiceRunnerModule
{
    public override void ConfigureRegistrationOptionsBuilders(IServiceRegistrationOptionsBuilders builders, IConfiguration configuration)
    {
        builders.AddOptionsBuilder<ApplicationRegistration.Options>(options =>
        {
            options.AddHandlersFromAssembly<MatrixServiceApplicationRegistration>();
        });
    }
}