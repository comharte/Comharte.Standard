using static Comharte.Utils.Logger.LoggerConfiguration;

namespace Comharte.Utils.Logger;

public static class LoggerRegistration
{
    private sealed class RegistrationMarker;

    public class RegistrationOptions
    {
        public RegistrationOptions(Action<RegistrationOptions>? builder)
        {
            ApplicationInsightsCredentials = null;
            builder?.Invoke(this);
        }

        public TokenCredential? ApplicationInsightsCredentials { get; set; }
    }

    public class RegistrationResult
    {
        public ILogger DiagnosticLogger { get; init; } = null!;
    }

    public static IServiceCollection AddLogger(this IServiceCollection services, IConfiguration appConfiguration, Action<RegistrationOptions>? optionsBuilder, out RegistrationResult result)
    {
        services.EnsureSingleRegistration<RegistrationMarker>();

        var options = new RegistrationOptions(optionsBuilder);

        var configuration = appConfiguration.GetRequiredSectionValue<LoggerConfiguration>(nameof(LoggerConfiguration));

        var logLevelController = new LoggerLevelController(configuration.MinimumLevel.Global);

        Log.Logger = new SerilogLoggerConfiguration()
            .ConfigureMinimumLevel(configuration.MinimumLevel)
            .ConfigureEnrich(configuration.Enrich)
            .WriteToConsole(configuration.Sinks.Console, logLevelController)
            .WriteToApplicationInsights(configuration.Sinks.ApplicationInsights, options, logLevelController)
            .CreateLogger();

        services.AddSerilog();

        result = new RegistrationResult()
        {
            DiagnosticLogger = new LoggerFactory()
            .AddSerilog(Log.Logger)
            .CreateLogger(nameof(RegistrationResult.DiagnosticLogger))
        };

        return services;
    }

    private static SerilogLoggerConfiguration ConfigureMinimumLevel(this SerilogLoggerConfiguration serilogConfiguration, LoggerConfigurationMinimumLevel minimumLevelConfiguration)
    {
        serilogConfiguration.MinimumLevel.Is(minimumLevelConfiguration.Global);

        foreach (var overrideConfiguration in minimumLevelConfiguration.Override)
        {
            serilogConfiguration.MinimumLevel.Override(overrideConfiguration.Key.Replace('-', '.'), overrideConfiguration.Value);
        }

        return serilogConfiguration;
    }

    private static SerilogLoggerConfiguration ConfigureEnrich(this SerilogLoggerConfiguration serilogConfiguration, LoggerConfigurationEnrich enrichConfiguration)
    {
        serilogConfiguration.Enrich.WithExceptionDetails();
        serilogConfiguration.Enrich.FromLogContext();

        foreach (var property in enrichConfiguration.Properties)
        {
            serilogConfiguration.Enrich.WithProperty(property.Key, property.Value);
        }

        return serilogConfiguration;
    }

    private static SerilogLoggerConfiguration WriteToConsole(this SerilogLoggerConfiguration serilogConfiguration, LoggerConfigurationSinkConsole sinkConfiguration, LoggerLevelController logLevelController)
    {
        if (sinkConfiguration.Enabled)
        {
            var levelSwitch = logLevelController.ConfigureSwitch(nameof(WriteToConsole), sinkConfiguration.MinimumLevel);
            serilogConfiguration.WriteTo.Console(levelSwitch: levelSwitch);
        }

        return serilogConfiguration;
    }

    private static SerilogLoggerConfiguration WriteToApplicationInsights(this SerilogLoggerConfiguration serilogConfiguration, LoggerConfigurationSinkApplicationInsights sinkConfiguration, RegistrationOptions options, LoggerLevelController logLevelController)
    {
        if (sinkConfiguration.Enabled)
        {
            if (string.IsNullOrEmpty(sinkConfiguration.InstrumentationKey))
            {
                throw new ConfigurationException("InstrumentationKey is required for Application Insights sink.");
            }

            if (options.ApplicationInsightsCredentials == null)
            {
                throw new ConfigurationException("ApplicationInsightsCredentials is required for Application Insights sink.");
            }

            var telemetryConverter = TelemetryConverter.Traces;
            var configuration = TelemetryConfiguration.CreateDefault();
            configuration.ConnectionString = $"InstrumentationKey={sinkConfiguration.InstrumentationKey}";
            configuration.SetAzureTokenCredential(options.ApplicationInsightsCredentials);

            var levelSwitch = logLevelController.ConfigureSwitch(nameof(WriteToApplicationInsights), sinkConfiguration.MinimumLevel);
            serilogConfiguration.WriteTo.ApplicationInsights(configuration, telemetryConverter, levelSwitch: levelSwitch);
        }

        return serilogConfiguration;
    }
}