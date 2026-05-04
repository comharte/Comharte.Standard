namespace Comharte.Core.DependencyInjection;

public interface IConfigurationValidator<TConfiguration>
    where TConfiguration : class
{
    public bool Validate(TConfiguration configuration, out List<string> failureMessage);
}

internal class ConfigurationValidatorWrapper<TConfiguration> : IConfigurationValidator<TConfiguration>
    where TConfiguration : class
{
    private readonly Dictionary<string, Func<TConfiguration, bool>> _validators;

    public ConfigurationValidatorWrapper(Dictionary<string, Func<TConfiguration, bool>>? validators = null)
    {
        _validators = validators ?? [];
    }

    public bool Validate(TConfiguration configuration, out List<string> failureMessages)
    {
        failureMessages = new List<string>();
        foreach (var (name, validator) in _validators)
        {
            if (!validator(configuration))
            {
                failureMessages.Add(name);
            }
        }

        return failureMessages.Count == 0;
    }
}