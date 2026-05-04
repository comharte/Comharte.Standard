namespace Comharte.Core.Time;

public static class TimeRegistration
{
    public class Options
    {
        public Options(Action<Options>? optionsBuilder = null)
        {
            TimeProvider = TimeProvider.System;

            optionsBuilder?.Invoke(this);
        }

        public TimeProvider TimeProvider { get; set; }
    }

    public static IServiceCollection AddTime(this IServiceCollection services, Action<Options>? optionsBuilder = null)
    {
        if (!services.IsRegistered<TimeService>())
        {
            var options = new Options(optionsBuilder);
            var timeService = new TimeService(options.TimeProvider);

            services
                .AddSingleton(timeService)
                .AddSingleton<ITimeService>(timeService);
        }

        return services;
    }
}