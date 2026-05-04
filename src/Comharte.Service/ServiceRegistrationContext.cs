namespace Comharte.Service;

public class ServiceRegistrationContext
{
    private readonly ServiceRegistrationOptionsBuilders _optionsBuilder;

    private readonly ServiceMode _mode;

    private readonly ILogger _diagnosticLogger;

    public ServiceRegistrationContext(ServiceRegistrationOptionsBuilders optionsBuilder, ServiceMode mode, ILogger diagnosticLogger)
    {
        _optionsBuilder = optionsBuilder;
        _mode = mode;
        _diagnosticLogger = diagnosticLogger;
    }

    public Action<TOptions>? GetOptionsBuilder<TOptions>()
        where TOptions : class
        => _optionsBuilder.GetOptionsBuilder<TOptions>();

    public ILogger DiagnosticLogger => _diagnosticLogger;

    public ServiceMode Mode => _mode;
}