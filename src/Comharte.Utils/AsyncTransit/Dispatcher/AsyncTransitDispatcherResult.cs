namespace Comharte.Utils.AsyncTransit.Dispatcher;

public class AsyncTransitDispatcherResult<TKey>
{
    public const string TRANSIT_PATH_MAPPING_NOT_FOUND_REASON = "TRANSIT_PATH_MAPPING_NOT_FOUND";

    public const string TRANSIT_ADAPTER_NOT_FOUND_REASON = "TRANSIT_ADAPTER_NOT_FOUND";

    private const string UNPROCESSED_FAILURE_REASON = "UNPROCESSED_FAILURE_REASON";

    private readonly ImmutableHashSet<TKey> _successes;

    private readonly ImmutableHashSet<TKey> _criticalFailures;

    private readonly ImmutableArray<AsyncTransitDispatcherFailure<TKey>> _failuersDetails;

    public AsyncTransitDispatcherResult(IEnumerable<TKey> allKeys, IEnumerable<TKey> successes, IEnumerable<AsyncTransitDispatcherFailure<TKey>> failuers)
    {
        var allFailuers = allKeys
            //without successes
            .Except(successes)
            //without already identified failuers
            .Except(failuers.Select(f => f.Key))
            .Select(up => new AsyncTransitDispatcherFailure<TKey>(up, UNPROCESSED_FAILURE_REASON, null))
            //add already identified failuers
            .Concat(failuers);

        _criticalFailures = [.. allFailuers.Where(f => f.IsCritical()).Select(s => s.Key).Distinct()];
        _successes = [.. successes.Except(_criticalFailures).Distinct()];
        _failuersDetails = [.. failuers];
    }

    public IReadOnlyCollection<TKey> Successes => _successes;

    public IReadOnlyCollection<TKey> CriticalFailures => _criticalFailures;

    public IReadOnlyCollection<AsyncTransitDispatcherFailure<TKey>> FailuresDetails => _failuersDetails;
}