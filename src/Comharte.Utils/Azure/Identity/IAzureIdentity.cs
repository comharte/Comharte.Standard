namespace Comharte.Utils.Azure.Identity;

public interface IAzureIdentity
{
    TokenCredential Credentials { get; }

    Task<string> GetTokenAsync(string scope, CancellationToken cancellationToken);

    Task<string> GetTokenAsync(string scope, string? parentRequestId, CancellationToken cancellationToken);

    Task<string> GetSelfTokenAsync(CancellationToken cancellationToken);
}