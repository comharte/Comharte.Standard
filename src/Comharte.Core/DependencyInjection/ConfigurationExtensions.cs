namespace Comharte.Core.DependencyInjection;

public static class ConfigurationExtensions
{
    public static TConfiguration Create<TConfiguration>(this IConfiguration configurationSource, IConfigurationValidator<TConfiguration> validator)
        where TConfiguration : class
    {
        var configuration = configurationSource.GetSection(typeof(TConfiguration).Name).Get<TConfiguration>()
            ?? throw new ConfigurationException($"Configuration section '{typeof(TConfiguration).Name}' is missing or invalid.");

        if (!validator.Validate(configuration, out var failures))
        {
            throw new ConfigurationException($"Configuration '{typeof(TConfiguration).Name}' is invalid. Failures: {string.Join(", ", failures)}");
        }

        return configuration;
    }

    public static TConfiguration Create<TConfiguration>(this IConfiguration configurationSource, Dictionary<string, Func<TConfiguration, bool>>? validators)
        where TConfiguration : class
        => configurationSource.Create(new ConfigurationValidatorWrapper<TConfiguration>(validators));

    public static TConfiguration Create<TConfiguration>(this IConfiguration configurationSource)
        where TConfiguration : class
        => configurationSource.Create(new ConfigurationValidatorWrapper<TConfiguration>());
}