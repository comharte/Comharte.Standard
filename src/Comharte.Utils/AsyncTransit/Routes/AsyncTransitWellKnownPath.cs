namespace Comharte.Utils.AsyncTransit.Routes;

public class AsyncTransitWellKnownPath : Enumeration
{
    private static readonly AsyncTransitWellKnownPath _internalProcessing = new(Guid.Parse("4b3552f1-10e5-49b6-85b6-1d6b9934f763"), "internal-processing");
    private static readonly AsyncTransitWellKnownPath _globalEvents = new(Guid.Parse("b2eef522-b9db-4cc3-b53d-0f26367acdac"), "global-events");

    public static AsyncTransitWellKnownPath INTERNAL_PROCESSING => _internalProcessing;
    public static AsyncTransitWellKnownPath GLOBAL_EVENTS => _globalEvents;

    public AsyncTransitWellKnownPath(Guid globalId, string key)
        : base(globalId, key)
    { }
}