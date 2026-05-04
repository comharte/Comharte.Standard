namespace Comharte.Utils.Azure.Identity;

public interface IAzureIdentityProvider : IReadOnlyDictionary<string, IAzureIdentity>
{
    IAzureIdentity Default { get; }
}