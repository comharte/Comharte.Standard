namespace Comharte.Tests.Unit.Comharte.Core.Http;

public class HttpRequestMessageExtensionsTests
{
    [Fact]
    public void AddBearerAuthorization_SetsAuthorizationHeader()
    {
        // Arrange
        var request = new HttpRequestMessage();
        var token = "test-token";

        // Act
        request.AddBearerAuthorization(token);

        // Assert
        Assert.NotNull(request.Headers.Authorization);
        Assert.Equal("Bearer", request.Headers.Authorization!.Scheme);
        Assert.Equal(token, request.Headers.Authorization!.Parameter);
    }

    [Fact]
    public void AddBearerAuthorization_OverridesExistingAuthorizationHeader()
    {
        // Arrange
        var request = new HttpRequestMessage();
        request.Headers.Authorization = new AuthenticationHeaderValue("Basic", "old-token");
        var newToken = "new-bearer-token";

        // Act
        request.AddBearerAuthorization(newToken);

        // Assert
        Assert.Equal("Bearer", request.Headers.Authorization!.Scheme);
        Assert.Equal(newToken, request.Headers.Authorization!.Parameter);
    }
}