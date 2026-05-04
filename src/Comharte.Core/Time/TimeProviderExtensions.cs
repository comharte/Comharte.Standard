namespace Comharte.Core.Time;

public static class TimeProviderExtensions
{
    public static DateTime SystemDate(this TimeProvider timeProvider)
        => timeProvider.GetUtcNow().DateTime;
}