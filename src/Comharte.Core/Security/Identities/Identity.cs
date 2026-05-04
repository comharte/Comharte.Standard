namespace Comharte.Core.Security.Identities;

public class Identity : IIdentity
{
    public static readonly Identity ANONYMOUS = CreateInternal(Guid.Parse("00000000-0000-0000-0000-000000000000"), IdentityType.ANONYMOUS);

    public static readonly Identity SYSTEM = CreateInternal(Guid.Parse("00000000-0000-0000-0000-000000000001"), IdentityType.SYSTEM);

    private static Identity CreateInternal(Guid globalId, IdentityType identityType)
        => new(
            [
                new Claim(IdentityClaimTypes.GLOBAL_ID, globalId.ToString()),
                new Claim(IdentityClaimTypes.IDENTITY_TYPE, identityType.ToString()),
            ]);

    private readonly ImmutableDictionary<string, StringValues> _claims;

    private readonly Guid _globalId;

    private readonly IdentityType _identityType;

    private readonly bool _isAuthenticated;

    public Identity(ClaimsPrincipal claimsPrincipal)
        : this(claimsPrincipal.Claims)
    { }

    private Identity(IEnumerable<Claim> claims)
    {
        _claims = claims
            .GroupBy(c => c.Type, claim => claim.Value)
            .ToImmutableDictionary(claimGroup => claimGroup.Key, claimGroupValues => new StringValues([.. claimGroupValues]));

        _globalId = GetRequiredClaim<Guid>(claims, IdentityClaimTypes.GLOBAL_ID);
        var identityType = GetRequiredClaim<string>(claims, IdentityClaimTypes.IDENTITY_TYPE);

        if (!Enum.TryParse(identityType, out _identityType))
        {
            throw new IdentityException($"Invalid identity type '{identityType}' in claim '{IdentityClaimTypes.IDENTITY_TYPE}'.");
        }

        _isAuthenticated = !_identityType.Equals(IdentityType.ANONYMOUS);
    }

    private static TValueType GetRequiredClaim<TValueType>(IEnumerable<Claim> allClaims, string claimType)
    {
        var claims = allClaims.SearchClaims<TValueType>(claimType);

        return claims.Count == 1
            ? claims[0]
            : throw new IdentityException($"Expected exactly one claim of type '{claimType}', but found {claims.Count()}.");
    }

    public IdentityType IdentityType => _identityType;

    public Guid GlobalId => _globalId;

    public StringValues this[string key] => _claims[key];

    public IEnumerable<string> Keys => _claims.Keys;

    public IEnumerable<StringValues> Values => _claims.Values;

    public int Count => _claims.Count;

    public bool IsAuthenticated => _isAuthenticated;

    public bool ContainsKey(string key)
        => _claims.ContainsKey(key);

    public IEnumerator<KeyValuePair<string, StringValues>> GetEnumerator()
        => _claims.GetEnumerator();

    public bool TryGetValue(string key, [MaybeNullWhen(false)] out StringValues value)
        => _claims.TryGetValue(key, out value);

    IEnumerator IEnumerable.GetEnumerator()
        => _claims.GetEnumerator();
}