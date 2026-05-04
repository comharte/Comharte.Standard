namespace Comharte.Utils.Logger;

public static class LoggerContext
{
    public static IDisposable AddProperty(string property, string value)
    {
        return LogContext.PushProperty(property, value);
    }
}