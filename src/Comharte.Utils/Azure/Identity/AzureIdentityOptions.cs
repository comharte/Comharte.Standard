namespace Comharte.Utils.Azure.Identity;

internal record AzureIdentityOptions
{
    public AzureIdentity? DefaultIdentity { get; init; }
}