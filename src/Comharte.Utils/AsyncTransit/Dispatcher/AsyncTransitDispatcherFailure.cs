namespace Comharte.Utils.AsyncTransit.Dispatcher;

public abstract record AsyncTransitDispatcherFailure(string Reason, AsyncTransitRoutePath? Path);

public record AsyncTransitDispatcherFailure<TKey>(TKey Key, string Reason, AsyncTransitRoutePath? Path) : AsyncTransitDispatcherFailure(Reason, Path);

public static class AsyncTransitDispatcherFailureExtensions
{
    public static bool IsCritical(this AsyncTransitDispatcherFailure failure)
        => failure.Path == null || !failure.Path.IsOptional;

    public static string GetPathDetails(this AsyncTransitDispatcherFailure failure)
        => failure.Path == null
        ? GetEmptyPathDetails()
        : GetPathDetails(failure.Path);

    public static string GetPathDetails(AsyncTransitRoutePath path)
        => $"{path.Type}/{GetPathOptionalCode(path.IsOptional)}/{path.Path}";

    public static string GetPathOptionalCode(bool isOptional)
        => isOptional ? "OPT" : "REQ";

    public static string GetEmptyPathDetails()
        => "EMPTY_TRANSIT_PATH";
}