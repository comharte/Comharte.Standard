namespace Comharte.Core.Threading;

internal class TaskHandlerFactoryContext
{
    internal sealed class Threading;

    private readonly IHostApplicationLifetime _hostLifetime;

    private readonly ILogger<Threading> _logger;

    public TaskHandlerFactoryContext(IHostApplicationLifetime hostLifetime, ILogger<Threading> logger)
    {
        _hostLifetime = hostLifetime;
        _logger = logger;
    }

    public CancellationToken CancellationToken => _hostLifetime.ApplicationStopping;

    public ILogger Logger => _logger;

    public TimeSpan? CleanUpTaskInterval { get; set; }
}