namespace Comharte.Utils.Logger;

internal class LoggerLevelController
{
    private const string GLOBAL_SWITCH_KEY = "Global";

    private readonly Dictionary<string, LoggingLevelSwitch> _switches = [];

    public LoggerLevelController(LogEventLevel logEventLevel)
    {
        _switches.Add(GLOBAL_SWITCH_KEY, new LoggingLevelSwitch(logEventLevel));
    }

    public IReadOnlyDictionary<string, LogEventLevel> GetCurrentLevels()
        => _switches.ToDictionary(s => s.Key, s => s.Value.MinimumLevel);

    public void ChangeLevel(string switchKey, LogEventLevel logEventLevel)
    {
        if (!_switches.TryGetValue(switchKey, out var levelSwitch))
        {
            throw new InvalidRequestException($"{switchKey} switch key not found");
        }

        levelSwitch.MinimumLevel = logEventLevel;
    }

    internal LoggingLevelSwitch ConfigureSwitch(string switchKey, LogEventLevel? logEventLevel = null)
    {
        if (_switches.ContainsKey(switchKey))
        {
            throw new InternalServiceCriticalException($"{switchKey} switch key already exists");
        }

        var levelSwitch = new LoggingLevelSwitch(logEventLevel ?? _switches[GLOBAL_SWITCH_KEY].MinimumLevel);
        _switches.Add(switchKey, levelSwitch);
        return levelSwitch;
    }
}