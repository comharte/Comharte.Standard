namespace Comharte.Tests.Unit.Comharte.Core.DependencyInjection;

public class ConfigurationExtensionsTests
{
    private class TestConfig
    {
        public string Name { get; set; } = string.Empty;
        public int Value { get; set; }
    }

    private class AlwaysValidValidator : IConfigurationValidator<TestConfig>
    {
        public bool Validate(TestConfig config, out List<string> failures)
        {
            failures = [];
            return true;
        }
    }

    private class AlwaysInvalidValidator : IConfigurationValidator<TestConfig>
    {
        public bool Validate(TestConfig config, out List<string> failures)
        {
            failures = ["Invalid"];
            return false;
        }
    }

    private IConfiguration BuildConfig(Dictionary<string, string?> entries)
    {
        var builder = new ConfigurationBuilder();
        builder.AddInMemoryCollection(entries);
        return builder.Build();
    }

    [Fact]
    public void Create_Throws_WhenSectionMissing()
    {
        var config = BuildConfig(new Dictionary<string, string?>());
        var validator = new AlwaysValidValidator();

        var ex = Assert.Throws<ConfigurationException>(() => config.Create<TestConfig>(validator));
        Assert.Contains("missing or invalid", ex.Message);
    }

    [Fact]
    public void Create_Throws_WhenValidationFails()
    {
        var config = BuildConfig(new Dictionary<string, string?>
        {
            { "TestConfig:Name", "Test" },
            { "TestConfig:Value", "42" }
        });
        var validator = new AlwaysInvalidValidator();

        var ex = Assert.Throws<ConfigurationException>(() => config.Create<TestConfig>(validator));
        Assert.Contains("invalid", ex.Message);
        Assert.Contains("Invalid", ex.Message);
    }

    [Fact]
    public void Create_ReturnsConfig_WhenValid()
    {
        var config = BuildConfig(new Dictionary<string, string?>
        {
            { "TestConfig:Name", "Test" },
            { "TestConfig:Value", "42" }
        });
        var validator = new AlwaysValidValidator();

        var result = config.Create<TestConfig>(validator);

        Assert.NotNull(result);
        Assert.Equal("Test", result.Name);
        Assert.Equal(42, result.Value);
    }

    [Fact]
    public void Create_WithDictionaryValidators_ReturnsConfig_WhenValid()
    {
        var config = BuildConfig(new Dictionary<string, string?>
        {
            { "TestConfig:Name", "Test" },
            { "TestConfig:Value", "42" }
        });

        var validators = new Dictionary<string, Func<TestConfig, bool>>
        {
            { "NameNotEmpty", c => !string.IsNullOrEmpty(c.Name) },
            { "ValuePositive", c => c.Value > 0 }
        };

        var result = config.Create(validators);

        Assert.NotNull(result);
        Assert.Equal("Test", result.Name);
        Assert.Equal(42, result.Value);
    }

    [Fact]
    public void Create_WithDictionaryValidators_Throws_WhenInvalid()
    {
        var config = BuildConfig(new Dictionary<string, string?>
        {
            { "TestConfig:Name", "" },
            { "TestConfig:Value", "-1" }
        });

        var validators = new Dictionary<string, Func<TestConfig, bool>>
        {
            { "NameNotEmpty", c => !string.IsNullOrEmpty(c.Name) },
            { "ValuePositive", c => c.Value > 0 }
        };

        var ex = Assert.Throws<ConfigurationException>(() => config.Create(validators));
        Assert.Contains("invalid", ex.Message);
        Assert.Contains("NameNotEmpty", ex.Message);
        Assert.Contains("ValuePositive", ex.Message);
    }

    [Fact]
    public void Create_WithoutValidator_ReturnsConfig()
    {
        var config = BuildConfig(new Dictionary<string, string?>
        {
            { "TestConfig:Name", "Test" },
            { "TestConfig:Value", "42" }
        });

        var result = config.Create<TestConfig>();

        Assert.NotNull(result);
        Assert.Equal("Test", result.Name);
        Assert.Equal(42, result.Value);
    }
}