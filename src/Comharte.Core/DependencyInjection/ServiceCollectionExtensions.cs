namespace Comharte.Core.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static bool IsRegistered<TService>(this IServiceCollection services)
        => services.Any(x => x.ServiceType == typeof(TService));

    public static bool IsRegistered<TService>(this IServiceCollection services, ServiceLifetime lifetime)
        => services.Any(x => x.ServiceType == typeof(TService) && x.Lifetime.Equals(lifetime));

    public static IServiceCollection ThrowIfRegistered<TService>(this IServiceCollection services)
    {
        if (services.IsRegistered<TService>())
        {
            throw new ConfigurationException($"Service of type {typeof(TService).FullName} is already registered.");
        }

        return services;
    }

    public static IServiceCollection EnsureSingleRegistration<TMarker>(this IServiceCollection services)
        where TMarker : class
        => services
            .ThrowIfRegistered<TMarker>()
            .AddSingleton<TMarker>();

    public static IServiceCollection ThrowIfRegistered<TService>(this IServiceCollection services, ServiceLifetime lifetime)
    {
        if (services.IsRegistered<TService>(lifetime))
        {
            throw new ConfigurationException($"Service of type {typeof(TService).FullName} with lifetime {lifetime} is already registered.");
        }

        return services;
    }

    public static IServiceCollection ThrowIfDependencyNotRegistered<TService>(this IServiceCollection services)
    {
        if (!services.IsRegistered<TService>())
        {
            throw new ConfigurationException($"Service of type {typeof(TService).FullName} is not registered.");
        }

        return services;
    }

    public static IServiceCollection ThrowIfDependencyNotRegistered<TService>(this IServiceCollection services, ServiceLifetime lifetime)
    {
        if (!services.IsRegistered<TService>(lifetime))
        {
            throw new ConfigurationException($"Service of type {typeof(TService).FullName} with lifetime {lifetime} is not registered.");
        }

        return services;
    }

    public static IServiceCollection AddBindedValidatedOptions<TOptions>(this IServiceCollection services, string configurationPath, Dictionary<string, Func<TOptions, bool>> validators, bool validateOnStart)
        where TOptions : class
    {
        var optionsBuilder = services.AddOptions<TOptions>();

        optionsBuilder.BindConfiguration(configurationPath);

        foreach (var validator in validators)
        {
            optionsBuilder = optionsBuilder.Validate(validator.Value, validator.Key);
        }

        if (validateOnStart)
        {
            optionsBuilder = optionsBuilder.ValidateOnStart();
        }

        return services;
    }

    public static IServiceCollection AddBindedValidatedOptions<TOptions>(this IServiceCollection services, Dictionary<string, Func<TOptions, bool>> validators, bool validateOnStart)
        where TOptions : class
        => services.AddBindedValidatedOptions(typeof(TOptions).Name, validators, validateOnStart);

    public static IServiceCollection AddBindedValidatedOptions<TOptions>(this IServiceCollection services, Dictionary<string, Func<TOptions, bool>> validators)
        where TOptions : class
        => services.AddBindedValidatedOptions(validators, true);

    public static IServiceCollection AddBindedOptions<TOptions>(this IServiceCollection services)
        where TOptions : class
        => services.AddBindedValidatedOptions<TOptions>([], false);

    public static IServiceCollection AddServices<TServiceType>(this IServiceCollection services, IEnumerable<Type> serviceTypes, ServiceLifetime lifetime)
    {
        foreach (var type in serviceTypes)
        {
            services.Add(new ServiceDescriptor(typeof(TServiceType), type, lifetime));
        }
        return services;
    }
}