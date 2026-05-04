namespace Comharte.Tests.Unit.Comharte.Core.Security;

public class ClaimsExtensionsTests
{
    [Fact]
    public void SearchClaims_ReturnsConvertedValues_ForMatchingClaimTypes()
    {
        // Arrange
        var claims = new List<Claim>
        {
            new("user_id", "42"),
            new("role", "admin"),
            new("user_id", "7"),
            new("other", "not-used")
        };

        // Act
        var result = claims.SearchClaims<int>("user_id");

        // Assert
        Assert.Equal([42, 7], result);
    }

    [Fact]
    public void SearchClaims_IgnoresNonMatchingClaimTypes()
    {
        // Arrange
        var claims = new List<Claim>
        {
            new ("user_id", "42"),
            new ("role", "admin")
        };

        // Act
        var result = claims.SearchClaims<int>("role");

        // Assert
        Assert.Empty(result); // "admin" cannot be converted to int
    }

    [Fact]
    public void SearchClaims_ReturnsEmptyList_WhenNoClaimsMatch()
    {
        // Arrange
        var claims = new List<Claim>
        {
            new ("user_id", "42")
        };

        // Act
        var result = claims.SearchClaims<int>("missing_type");

        // Assert
        Assert.Empty(result);
    }

    [Fact]
    public void SearchClaims_HandlesCaseInsensitiveClaimTypeMatching()
    {
        // Arrange
        var claims = new List<Claim>
        {
            new ("User_Id", "100"),
            new ("USER_ID", "200")
        };

        // Act
        var result = claims.SearchClaims<int>("user_id");

        // Assert
        Assert.Equal([100, 200], result);
    }

    [Fact]
    public void SearchClaims_SkipsClaimsWithConversionFailure()
    {
        // Arrange
        var claims = new List<Claim>
        {
            new ("user_id", "not-an-int"),
            new ("user_id", "123")
        };

        // Act
        var result = claims.SearchClaims<int>("user_id");

        // Assert
        Assert.Equal([123], result);
    }
}