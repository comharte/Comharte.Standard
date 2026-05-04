namespace Comharte.Core.Threading;

public static class ThreadingRegistrationExtensions
{
    public static IServiceCollection AddThreading(this IServiceCollection services)
    {
        if (!services.IsRegistered<TaskHandlerFactory>())
        {
            services
                .AddSingleton<TaskHandlerFactoryContext>()
                .AddSingleton<TaskHandlerFactory>()
                .AddSingleton<ITaskHandlerFactory>(sp => sp.GetRequiredService<TaskHandlerFactory>());
        }

        return services;
    }
}