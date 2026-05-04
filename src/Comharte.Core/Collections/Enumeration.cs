namespace Comharte.Core.Collections;

public abstract class Enumeration : IEquatable<Enumeration>
{
    public static implicit operator Guid(Enumeration enumeration) => enumeration.GlobalId;

    public static implicit operator string(Enumeration enumeration) => enumeration.Key;

    private static readonly Dictionary<Type, object> _cache = [];

    private static readonly object _cacheLock = new();

    private static IReadOnlyCollection<T> Create<T>()
        where T : Enumeration
    {
        lock (_cacheLock)
        {
            if (_cache.TryGetValue(typeof(T), out var cached))
            {
                return (ImmutableArray<T>)cached;
            }

            var properties = typeof(T)
                .GetProperties(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly)
                .Select(p => p.GetValue(null))
                .Cast<T>();

            var fields = typeof(T)
                .GetFields(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly)
                .Select(f => f.GetValue(null))
                .Cast<T>();

            var enumeation = ImmutableArray.CreateRange<T>(properties.Concat(fields));

            _cache.Add(typeof(T), enumeation);
            return enumeation;
        }
    }

    public static IReadOnlyCollection<T> GetAll<T>()
        where T : Enumeration
        => _cache.TryGetValue(typeof(T), out var cached)
            ? (ImmutableArray<T>)cached
            : Create<T>();

    public static T SingleOrDefault<T>(string? key, T defaultValue)
        where T : Enumeration
        => GetAll<T>().SingleOrDefault(e => !string.IsNullOrWhiteSpace(key) && e.Key.Equals(key, StringComparison.OrdinalIgnoreCase), defaultValue);

    public static T Single<T>(Guid? key)
        where T : Enumeration
        => GetAll<T>().Single(e => key.HasValue && e.GlobalId == key.Value);


    private readonly Guid _globalId;

    private readonly string _key;

    private readonly int _hashCode;

    protected Enumeration(Guid globalId, string key)
    {
        _globalId = globalId;
        _key = key;

        _hashCode = HashCode.Combine(GetType(), _globalId);
    }

    public Guid GlobalId { get => _globalId; }

    public string Key { get => _key; }

    public bool Equals(Enumeration? other)
        => other != null
        && other._hashCode.Equals(_hashCode);

    public override bool Equals(object? obj)
        => obj is Enumeration other && Equals(other);

    public override int GetHashCode()
        => _hashCode;

    public override string ToString()
        => _key;
}