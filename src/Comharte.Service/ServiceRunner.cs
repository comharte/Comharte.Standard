using Comharte.Utils.Azure.KeyVault;

namespace Comharte.Service;

public class ServiceRunner
{
    public static ServiceRunner Create(string[] args, params IConfigurationSource[] configurationSources)
        => new(null, args, configurationSources);

    public static ServiceRunner Create(ServiceMode runMode, string[] args, params IConfigurationSource[] configurationSources)
        => new(runMode, args, configurationSources);

    private const string SERVICE_MODE_CONFIGURATION_KEY = "SERVICE_RUN_AS";

    private readonly Queue<IServiceRunnerModuleServiceRegistration> _serviceRegistrations;

    private readonly Queue<IServiceRunnerModuleRegistrationOptionsBuilders> _serviceRegistrationOptionsBuilders;

    private readonly Queue<IServiceRunnerModuleHostConfiguration> _hostConfigurations;

    private readonly ServiceRegistrationOptionsBuilders _registrationContextOptionsBuilders;

    private readonly ServiceMode _mode;

    private readonly IHostApplicationBuilder _hostBuilder;

    private readonly Func<IHost> _hostFactory;

    private readonly ServiceRegistrationContext _registrationContext;

    private readonly ILogger _diagnosticLogger;

    private ServiceRunner(ServiceMode? runMode, string[] args, params IConfigurationSource[] configurationSources)
    {
        _serviceRegistrations = [];
        _serviceRegistrationOptionsBuilders = [];
        _hostConfigurations = [];
        _registrationContextOptionsBuilders = new();

        _mode = runMode ?? ServiceMode.Find(Environment.GetEnvironmentVariable(SERVICE_MODE_CONFIGURATION_KEY));
        if (!_mode.Runnable)
        {
            throw new ConfigurationException($"Invalid or not specified service mode. Set {SERVICE_MODE_CONFIGURATION_KEY} environmental variable");
        }

        if (_mode.ServerEnabled)
        {
            _hostBuilder = WebApplication.CreateBuilder(args);
            _hostFactory = () => ((WebApplicationBuilder)_hostBuilder).Build();
        }
        else
        {
            _hostBuilder = Host.CreateApplicationBuilder(args);
            _hostFactory = () => ((HostApplicationBuilder)_hostBuilder).Build();
        }

        foreach (var configurationSource in configurationSources)
        {
            _hostBuilder.Configuration.Add(configurationSource);
        }

        _hostBuilder.AddAzureKeyVaultConfiguration();

        _hostBuilder.Services.AddLogger(_hostBuilder.Configuration, options =>
        {
            options.ApplicationInsightsCredentials = _hostBuilder
            .Configuration
            .CreateAzureIdentityProvider()
            .Default
            .Credentials;
        }, out var loggerRegistrationResult);
        _diagnosticLogger = loggerRegistrationResult.DiagnosticLogger;

        _registrationContext = new ServiceRegistrationContext(_registrationContextOptionsBuilders, _mode, _diagnosticLogger);

        EnqueueBuiltInModulesIfCompatible(priorityModules: true);

        _diagnosticLogger.LogInformation("Initialazing service runner in mode: {Mode}", _mode);
    }

    public ServiceRunner WithModules(params IServiceRunnerModule[] modules)
    {
        EnqueueModulesIfCompatible(modules);
        return this;
    }

    public ServiceRunner WithModulesServiceRegistrations(params IServiceRunnerModuleHostConfiguration[] modules)
    {
        EnqueueModulesIfCompatible(modules);
        return this;
    }

    public ServiceRunner WithModulesHostConfigurations(params IServiceRunnerModuleServiceRegistration[] modules)
    {
        EnqueueModulesIfCompatible(modules);
        return this;
    }

    public async Task Run()
    {
        EnqueueBuiltInModulesIfCompatible(priorityModules: false);

        while (_serviceRegistrationOptionsBuilders.TryDequeue(out var serviceRegistrationOptionsBuilder))
        {
            _diagnosticLogger.LogInformation("Running module service registration options builder for {ModuleName}", serviceRegistrationOptionsBuilder.GetType().FullName!);
            serviceRegistrationOptionsBuilder.ConfigureRegistrationOptionsBuilders(_registrationContextOptionsBuilders, _hostBuilder.Configuration);
        }

        while (_serviceRegistrations.TryDequeue(out var serviceRegistrations))
        {
            _diagnosticLogger.LogInformation("Running module service registration for {ModuleName}", serviceRegistrations.GetType().FullName!);
            serviceRegistrations.RegisterServices(_hostBuilder.Services, _hostBuilder.Configuration, _registrationContext);
        }

        var host = _hostFactory();

        while (_hostConfigurations.TryDequeue(out var hostConfiguration))
        {
            _diagnosticLogger.LogInformation("Running module host configuration for {ModuleName}", hostConfiguration.GetType().FullName!);
            await hostConfiguration.ConfigureHost(host, _registrationContext);
        }

        await host.RunAsync();
    }

    private void EnqueueModulesIfCompatible(params IServiceRunnerModuleCompatibility[] modules)
    {
        for (int i = 0; i < modules.Length; i++)
        {
            var module = modules[i];

            if (!module.IsCompatibleWith(_mode))
            {
                _diagnosticLogger.LogInformation("Module incompatible with service running moge: {ModuleName}", module.GetType().FullName!);
                continue;
            }

            if (module is IServiceRunnerModuleServiceRegistration serviceRegistration)
            {
                _diagnosticLogger.LogInformation("Enqueuing module service registration: {ModuleName}", serviceRegistration.GetType().FullName!);
                _serviceRegistrations.Enqueue(serviceRegistration);
            }
            if (module is IServiceRunnerModuleRegistrationOptionsBuilders serviceRegistrationOptionsBuilder)
            {
                _diagnosticLogger.LogInformation("Enqueuing module service registration options builder: {ModuleName}", serviceRegistrationOptionsBuilder.GetType().FullName!);
                _serviceRegistrationOptionsBuilders.Enqueue(serviceRegistrationOptionsBuilder);
            }
            if (module is IServiceRunnerModuleHostConfiguration hostConfiguration)
            {
                _diagnosticLogger.LogInformation("Enqueuing module host configuration: {ModuleName}", hostConfiguration.GetType().FullName!);
                _hostConfigurations.Enqueue(hostConfiguration);
            }
        }
    }

    private void EnqueueBuiltInModulesIfCompatible(bool priorityModules)
    {
        if (priorityModules)
        {
            EnqueueModulesIfCompatible(new ServerModule());
        }
        else
        {
            EnqueueModulesIfCompatible(new CoreModule());
            EnqueueModulesIfCompatible(new ServiceModule());
            EnqueueModulesIfCompatible(new UtilsModule());
        }
    }
}