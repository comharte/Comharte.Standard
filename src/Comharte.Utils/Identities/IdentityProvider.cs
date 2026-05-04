namespace Comharte.Utils.Identities;

internal class IdentityProvider : IIdentityProvider
{
    private readonly object _authenticationLock = new();

    private IIdentity _currentIdentity;

    private readonly IEnumerable<IIdentityProviderAuthenticationCallback> _authenticationCallbacks;

    public IdentityProvider(IEnumerable<IIdentityProviderAuthenticationCallback> authenticationCallbacks)
    {
        _currentIdentity = Identity.ANONYMOUS;
        _authenticationCallbacks = authenticationCallbacks;
    }

    private void Authenticate(IIdentity identity)
    {
        lock (_authenticationLock)
        {
            if (_currentIdentity.IsAuthenticated)
            {
                throw new InternalServiceCriticalException("An identity is already authenticated. Multiple identities are not supported.");
            }

            if (!identity.IsAuthenticated)
            {
                throw new InternalServiceCriticalException("Cannot authenticate an anonymous identity.");
            }

            _currentIdentity = identity;
        }

        foreach (var callback in _authenticationCallbacks)
        {
            callback.OnAuthentication(identity);
        }
    }

    public void Authenticate(ClaimsPrincipal claimsPrincipal)
        => Authenticate(new Identity(claimsPrincipal));

    public bool TryAuthenticate(ClaimsPrincipal claimsPrincipal)
    {
        var identity = new Identity(claimsPrincipal);

        if (identity.IsAuthenticated)
        {
            Authenticate(identity);
        }

        return identity.IsAuthenticated;
    }

    public void AuthenticateSystem()
        => Authenticate(Identity.SYSTEM);

    public IIdentity GetIdentity()
        => _currentIdentity;
}