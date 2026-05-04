namespace Comharte.Tests.Unit.Comharte.Core.Configuration;

public class IConfigurationExtensionsTests
{
    private sealed class TestSection
    {
        public string? Name { get; set; }
    }

    private static IConfiguration CreateConfiguration(Dictionary<string, string?>? initialData = null)
    {
        var configurationBuilder = new ConfigurationBuilder();
        if (initialData != null)
        {
            configurationBuilder.AddInMemoryCollection(initialData);
        }
        return configurationBuilder.Build();
    }


    [Fact]
    public void TryGetValue_WithExistingKey_ReturnsTrueAndValue()
    {
        // Arrange
        var config = CreateConfiguration(new Dictionary<string, string?>
        {
            { "Key1", "Value1" }
        });

        // Act
        var result = config.TryGetValue(["Key1"], out var value);

        // Assert
        Assert.True(result);
        Assert.Equal("Value1", value);
    }

    [Fact]
    public void TryGetValue_WithNonExistingKey_ReturnsFalseAndNull()
    {
        // Arrange
        var config = CreateConfiguration();

        // Act
        var result = config.TryGetValue(["Key1"], out var value);

        // Assert
        Assert.False(result);
        Assert.Null(value);
    }

    [Fact]
    public void TryGetValue_WithNonExistingValue_ReturnsFalseAndNull()
    {
        // Arrange
        var config = CreateConfiguration(new Dictionary<string, string?>()
        {
            { "Key1", null }
        });

        // Act
        var result = config.TryGetValue(["Key1"], out var value);

        // Assert
        Assert.False(result);
        Assert.Null(value);
    }

    [Fact]
    public void TryGetValue_WithMultipleKeys_ReturnsFirstFoundValue()
    {
        // Arrange
        var config = CreateConfiguration(new Dictionary<string, string?>()
        {
            { "Key1", null },
            { "Key2", "Value2" }
        });

        // Act
        var result = config.TryGetValue(["Key1", "Key2"], out var value);

        // Assert
        Assert.True(result);
        Assert.Equal("Value2", value);
    }

    [Fact]
    public void GetRequiredValue_WithExistingKey_ReturnsValue()
    {
        // Arrange
        var config = CreateConfiguration(new Dictionary<string, string?>
        {
            { "Key1", null },
            { "Key2", "Value2" },
            { "Key3", "Value3" }
        });

        // Act
        var value = config.GetRequiredValue(["Key1", "Key2"]);

        // Assert
        Assert.Equal("Value2", value);
    }



    [Fact]
    public void GetRequiredValue_WithMissingKey_ThrowsArgumentException()
    {
        // Arrange
        var config = CreateConfiguration(new Dictionary<string, string?>
        {
            { "Key1", null },
            { "Key2", "Value2" },
            { "Key3", "Value3" }
        });

        // Act & Assert
        var ex = Assert.Throws<ArgumentException>(() => config.GetRequiredValue(["Key1", "Key4"]));
        Assert.Contains("Configuration missing key with value.", ex.Message);
    }

    [Fact]
    public void TryGetSectionValue_WithExistingSection_ReturnsTrueAndValue()
    {
        // Arrange
        var config = CreateConfiguration(new Dictionary<string, string?>()
        {
            { "Section1:Name", "Test" }
        });

        // Act
        var result = config.TryGetSectionValue("Section1", out TestSection? sectionValue);

        // Assert
        Assert.True(result);
        Assert.NotNull(sectionValue);
        Assert.Equal("Test", sectionValue!.Name);
    }

    [Fact]
    public void TryGetSectionValue_WithMissingSection_ReturnsFalseAndNull()
    {
        // Arrange
        var config = CreateConfiguration(new Dictionary<string, string?>()
        {
            { "Section2:Name", "Test" }
        });

        // Act
        var result = config.TryGetSectionValue("Section1", out TestSection? sectionValue);

        // Assert
        Assert.False(result);
        Assert.Null(sectionValue);
    }
}