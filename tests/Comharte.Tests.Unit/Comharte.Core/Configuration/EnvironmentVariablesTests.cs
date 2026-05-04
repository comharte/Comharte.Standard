namespace Comharte.Tests.Unit.Comharte.Core.Configuration;

public class EnvironmentVariablesTests
{
    private static EnvironmentVariables CreateEnvironmentVariables(List<string> argsVariables, Dictionary<string, string> envVariables)
    {
        foreach (var envVariable in envVariables)
        {
            Environment.SetEnvironmentVariable(envVariable.Key, envVariable.Value);
        }

        return new EnvironmentVariables(argsVariables.ToArray());
    }

    [Fact]
    public void TryGetVariable_ReturnsTrueAndValue_WhenEnvironmentVariableExists()
    {
        // Arrange
        var envVars = new Dictionary<string, string> { { "TEST_ENV", "env_value" } };
        var argsVars = new List<string>();
        var env = CreateEnvironmentVariables(argsVars, envVars);

        // Act
        var result = env.TryGetVariable(["TEST_ENV"], out var value);

        // Assert
        Assert.True(result);
        Assert.Equal("env_value", value);
    }

    [Fact]
    public void TryGetVariable_ReturnsTrueAndValue_WhenArgumentVariableExists()
    {
        // Arrange
        var envVars = new Dictionary<string, string>();
        var argsVars = new List<string> { "--TEST_ARG=arg_value" };
        var env = CreateEnvironmentVariables(argsVars, envVars);

        // Act
        var result = env.TryGetVariable(["TEST_ARG"], out var value);

        // Assert
        Assert.True(result);
        Assert.Equal("arg_value", value);
    }

    [Fact]
    public void TryGetVariable_ReturnsFalseAndNull_WhenVariableDoesNotExist()
    {
        // Arrange
        var envVars = new Dictionary<string, string>();
        var argsVars = new List<string>();
        var env = CreateEnvironmentVariables(argsVars, envVars);

        // Act
        var result = env.TryGetVariable(["MISSING_VAR"], out var value);

        // Assert
        Assert.False(result);
        Assert.Null(value);
    }

    [Fact]
    public void TryGetVariable_ReturnsFirstFoundValue_WhenMultipleNamesProvided()
    {
        // Arrange
        var envVars = new Dictionary<string, string> { { "FIRST", "first_value" }, { "SECOND", "second_value" } };
        var argsVars = new List<string> { "--THIRD=third_value" };
        var env = CreateEnvironmentVariables(argsVars, envVars);

        // Act
        var result = env.TryGetVariable(["FIRST", "SECOND", "THIRD"], out var value);

        // Assert
        Assert.True(result);
        Assert.Equal("first_value", value);
    }

    [Fact]
    public void TryGetVariable_ReturnsArgumentValue_WhenEnvironmentVariableIsMissing()
    {
        // Arrange
        var envVars = new Dictionary<string, string>();
        var argsVars = new List<string> { "--MY_VAR=arg_value" };
        var env = CreateEnvironmentVariables(argsVars, envVars);

        // Act
        var result = env.TryGetVariable(["MY_VAR"], out var value);

        // Assert
        Assert.True(result);
        Assert.Equal("arg_value", value);
    }

    [Fact]
    public void TryGetVariable_ReturnsConcatenatedArgumentValues_WhenMultipleArgsPresent()
    {
        // Arrange
        var envVars = new Dictionary<string, string>();
        var argsVars = new List<string> { "--MULTI=one", "--MULTI=two" };
        var env = CreateEnvironmentVariables(argsVars, envVars);

        // Act
        var result = env.TryGetVariable(["MULTI"], out var value);

        // Assert
        Assert.True(result);
        Assert.Equal("one;two", value);
    }

    [Fact]
    public void GetVariable_ReturnsValue_WhenVariableExists()
    {
        // Arrange
        var envVars = new Dictionary<string, string> { { "EXISTS", "exists_value" } };
        var argsVars = new List<string>();
        var env = CreateEnvironmentVariables(argsVars, envVars);

        // Act
        var value = env.GetVariable(["EXISTS"]);

        // Assert
        Assert.Equal("exists_value", value);
    }

    [Fact]
    public void GetVariable_ThrowsArgumentException_WhenVariableDoesNotExist()
    {
        // Arrange
        var envVars = new Dictionary<string, string>();
        var argsVars = new List<string>();
        var env = CreateEnvironmentVariables(argsVars, envVars);

        // Act & Assert
        var ex = Assert.Throws<ArgumentException>(() => env.GetVariable(["NOT_FOUND"]));
        Assert.Contains("Environmental parameter not found", ex.Message);
        Assert.Contains("NOT_FOUND", ex.Message);
    }
}