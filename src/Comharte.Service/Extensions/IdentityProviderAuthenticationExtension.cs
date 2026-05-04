namespace Comharte.Service.Extensions;

internal class IdentityProviderAuthenticationExtension : IIdentityProviderAuthenticationCallback
{
    private readonly IExecutionContext _executionContext;

    public IdentityProviderAuthenticationExtension(IExecutionContext executionContext)
    {
        _executionContext = executionContext;
    }

    public void OnAuthentication(IIdentity identity)
    {
        _executionContext.Properties.IdentityRef = identity.GlobalId.ToString();
        _executionContext.Properties.IdentityType = identity.IdentityType.ToString();
    }
}