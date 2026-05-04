namespace Comharte.Service.Application;

public static class ApplicationRegistration
{
    private static readonly Type[] _handlersInterfacesTypes = [typeof(IRequestHandler<,>), typeof(IRequestValidator<>), typeof(INotificationHandler<>), typeof(INotificationValidator<>)];

    public class Options
    {
        private readonly HashSet<Assembly> _applicationAssemblies = [];

        public Options(Action<Options>? builder)
        {
            builder?.Invoke(this);
        }

        internal IReadOnlyCollection<Assembly> ApplicationAssembliest => _applicationAssemblies;

        public void AddHandlersFromAssembly(Assembly assembly)
            => _applicationAssemblies.Add(assembly);

        public void AddHandlersFromAssembly<TAnyAssemblyType>()
            => AddHandlersFromAssembly(typeof(TAnyAssemblyType).Assembly);
    }

    public static IServiceCollection AddApplication(this IServiceCollection services, IConfiguration configuration, Action<Options>? optionsBuilder)
    {
        services.ThrowIfRegistered<IApplication>();

        var options = new Options(optionsBuilder);

        services.AddScoped<Application>()
            .AddScoped<IApplication>(sp => sp.GetRequiredService<Application>())
            .AddSingleton<IApplicationFactory, ApplicationFactory>()
            .AddScoped<ApplicationOrchestration>()
            .AddScoped<IDomainCallbackOrchestration, DomainCallbackOrchestration>()
            .AddScoped<IIdempotencyOrchestration, IdempotencyOrchestration>()
            .AddScoped<IMessagingOrchestration, MessagingOrchestration>()
            .AddScoped<ITransactionOrchestrator, TransactionOrchestrator>()
            .AddScoped<IApplicationDependencies, ApplicationDependencies>()
            .AddApplicationAutoRegistrations(options.ApplicationAssembliest);

        return services;
    }

    private static IServiceCollection AddApplicationAutoRegistrations(this IServiceCollection services, IEnumerable<Assembly> assemblies)
    {
        foreach (var type in assemblies.GetNonAbstractClassTypes())
        {
            services.AddHandlers(type);
        }
        return services;
    }

    private static IServiceCollection AddHandlers(this IServiceCollection services, Type type)
    {
        foreach (var interfaceType in type.GetInterfaces())
        {
            if (interfaceType.IsGenericType)
            {
                if (_handlersInterfacesTypes.Contains(interfaceType.GetGenericTypeDefinition()))
                {
                    services.TryAddScoped(type);
                    services.AddScoped(interfaceType, sp => sp.GetRequiredService(type));
                }

                if (interfaceType.GetGenericTypeDefinition() == typeof(INotificationHandler<>))
                {
                    //Register keyd notificatoin handler for notification full type name
                    var notificationType = interfaceType.GetGenericArguments().Single();
                    var notificationExecutionAdapterType = typeof(KeyedNotificationHandlerExecutionAdapter<>).MakeGenericType(notificationType);
                    services.AddScoped(notificationExecutionAdapterType);
                    services.AddKeyedNotificationHandler(notificationType.GetNotificationHandlerKey(), notificationExecutionAdapterType);

                    //Register keyd notificatoin handler for base event full type name
                    var notificationBaseType = notificationType.BaseType;
                    var notificationBaseIsEvent = notificationBaseType?.GetInterfaces().Any(i => i == typeof(IEvent)) ?? false;

                    if (notificationBaseIsEvent)
                    {
                        services.AddKeyedNotificationHandler(notificationBaseType!.GetNotificationHandlerKey(), notificationExecutionAdapterType);
                    }

                    //Register keyd notificatoin handler for custom key
                    if (notificationExecutionAdapterType.TryGetStaticValue("NotificationKey", out var val)
                        && !string.IsNullOrWhiteSpace(val?.ToString()))
                    {
                        services.AddKeyedNotificationHandler(val!.ToString()!, notificationExecutionAdapterType);
                    }
                }
            }
        }

        return services;
    }

    private static string GetNotificationHandlerKey(this Type notificationType)
        => !string.IsNullOrWhiteSpace(notificationType.FullName)
            ? notificationType.FullName!
            : throw new ConfigurationException($"Empty notification key for type: {notificationType.Name}");

    private static IServiceCollection AddKeyedNotificationHandler(this IServiceCollection services, string notificationKey, Type keyedNotificationHandler)
        => services.AddKeyedScoped<IKeyedNotificationHandlerExecutionAdapter>(notificationKey, (sp, obj) => (IKeyedNotificationHandlerExecutionAdapter)sp.GetRequiredService(keyedNotificationHandler));

}