namespace Comharte.Utils.Logger;

internal class LoggerConfiguration
{
    public class LoggerConfigurationMinimumLevel
    {
        public LogEventLevel Global { get; set; }

        public Dictionary<string, LogEventLevel> Override { get; set; } = [];
    }

    public class LoggerConfigurationEnrich
    {
        public Dictionary<string, string> Properties { get; set; } = [];
    }

    public class LoggerConfigurationSinkApplicationInsights
    {
        public bool Enabled { get; set; }

        public LogEventLevel? MinimumLevel { get; set; }

        public string InstrumentationKey { get; set; } = string.Empty;
    }

    public class LoggerConfigurationSinkConsole
    {
        public bool Enabled { get; set; }

        public LogEventLevel? MinimumLevel { get; set; }
    }

    public class LoggerConfigurationSinks
    {
        public LoggerConfigurationSinkApplicationInsights ApplicationInsights { get; set; } = new LoggerConfigurationSinkApplicationInsights();

        public LoggerConfigurationSinkConsole Console { get; set; } = new LoggerConfigurationSinkConsole();
    }

    public LoggerConfigurationMinimumLevel MinimumLevel { get; set; } = new LoggerConfigurationMinimumLevel();

    public LoggerConfigurationSinks Sinks { get; set; } = new LoggerConfigurationSinks();

    public LoggerConfigurationEnrich Enrich { get; set; } = new LoggerConfigurationEnrich();
}