namespace Comharte.Utils.Identities;

public interface IIdentityProviderAuthenticationCallback
{
    public void OnAuthentication(IIdentity identity);
}