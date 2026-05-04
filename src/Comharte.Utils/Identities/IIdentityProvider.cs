namespace Comharte.Utils.Identities;

public interface IIdentityProvider
{
    public IIdentity GetIdentity();

    public void Authenticate(ClaimsPrincipal claimsPrincipal);

    public bool TryAuthenticate(ClaimsPrincipal claimsPrincipal);

    public void AuthenticateSystem();
}