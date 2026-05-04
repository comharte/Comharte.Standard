namespace Comharte.Core.DependencyInjection;

public interface IServiceRegistrationOptionsBuilders
{
    public IServiceRegistrationOptionsBuilders AddOptionsBuilder<TOptions>(Action<TOptions> newOptionsBuilder)
        where TOptions : class;
}

public class ServiceRegistrationOptionsBuilders : IServiceRegistrationOptionsBuilders
{
    private readonly Dictionary<Type, object> _optionsBuilders = [];

    public IServiceRegistrationOptionsBuilders AddOptionsBuilder<TOptions>(Action<TOptions> newOptionsBuilder)
        where TOptions : class
    {
        var optionsBuilder = GetOptionsBuilder<TOptions>()
            ?? (options => { });

        optionsBuilder += newOptionsBuilder;

        _optionsBuilders[typeof(TOptions)] = optionsBuilder;

        return this;
    }

    public Action<TOptions>? GetOptionsBuilder<TOptions>()
        where TOptions : class
    {
        if (_optionsBuilders.TryGetValue(typeof(TOptions), out var optionsBuilderObject))
        {
            return (Action<TOptions>)optionsBuilderObject;
        }
        return null;
    }
}