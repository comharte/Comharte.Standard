namespace Comharte.Utils.AsyncTransit.Dispatcher;

public class AsyncTransitDispatcherResultBuilder<TKey>
{
    private readonly HashSet<TKey> _allKeys;

    private readonly ConcurrentBag<AsyncTransitDispatcherFailure<TKey>> _failures;

    private readonly ConcurrentBag<TKey> _success;

    private bool _isSealed;

    public AsyncTransitDispatcherResultBuilder(IEnumerable<TKey> allKeys)
    {
        _allKeys = [.. allKeys.Distinct()];
        _failures = [];
        _success = [];
        _isSealed = false;
    }

    private void ThrowIfSealed()
    {
        if (_isSealed)
        {
            throw new InternalServiceCriticalException("Builder is sealed. Cannot add more results.");
        }
    }

    public AsyncTransitDispatcherResultBuilder<TKey> AddFailureRange(IEnumerable<TKey> keys, string reason, AsyncTransitRoutePath? routePath)
    {
        ThrowIfSealed();
        foreach (var key in keys)
        {
            _failures.Add(new AsyncTransitDispatcherFailure<TKey>(key, reason, routePath));
        }
        return this;
    }

    public AsyncTransitDispatcherResultBuilder<TKey> AddFailure(TKey key, string reason, AsyncTransitRoutePath routePath)
        => AddFailureRange([key], reason, routePath);

    public AsyncTransitDispatcherResultBuilder<TKey> AddFailureTransitPathNotFound(IEnumerable<TKey> keys)
        => AddFailureRange(keys, AsyncTransitDispatcherResult<TKey>.TRANSIT_PATH_MAPPING_NOT_FOUND_REASON, null);

    public AsyncTransitDispatcherResultBuilder<TKey> AddFailureTransitAdapterNotFound(IEnumerable<TKey> keys)
        => AddFailureRange(keys, AsyncTransitDispatcherResult<TKey>.TRANSIT_ADAPTER_NOT_FOUND_REASON, null);

    public AsyncTransitDispatcherResultBuilder<TKey> AddSuccessRange(IEnumerable<TKey> keys)
    {
        ThrowIfSealed();
        foreach (var key in keys)
        {
            _success.Add(key);
        }
        return this;
    }

    public AsyncTransitDispatcherResultBuilder<TKey> AddSuccess(TKey key)
        => AddSuccessRange([key]);

    public AsyncTransitDispatcherResult<TKey> Build()
    {
        _isSealed = true;
        return new AsyncTransitDispatcherResult<TKey>(_allKeys, _success, _failures);
    }
}