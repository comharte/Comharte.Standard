namespace Comharte.Utils.ExecutionContext;

public static class ExecutionContextRegistrationExtensions
{
    public static IServiceCollection AddExecutionContext(this IServiceCollection services)
        => services.ThrowIfRegistered<ExecutionContext>()
        .AddScoped<ExecutionContextProvider>()
        .AddScoped<IExecutionContextProvider>(sp => sp.GetRequiredService<ExecutionContextProvider>())
        .AddScoped<IExecutionContext>(sp => sp.GetRequiredService<ExecutionContextProvider>().GetContext());
}