using MongoDbChangeSyncer.Messaging.DI;

using MassTransit;

using Microsoft.Extensions.DependencyInjection;

namespace MongoDbChangeSyncer.Messaging.MassTransit;

public static class MassTransitMessagingExtensions
{
    public static IServiceCollection AddConsistencyMassTransitMessaging(
        this IServiceCollection services,
        Action<IBusRegistrationConfigurator>? configureBus = null)
    {
        services.AddConsistencyMessaging<MassTransitConsistencyMessagePublisher>();

        services.AddMassTransit(cfg =>
        {
            cfg.AddConsumer<MassTransitConsistencyMessageConsumer>();
            configureBus?.Invoke(cfg);
        });

        return services;
    }

    public static IServiceCollection AddConsistencyMassTransitInMemoryMessaging(this IServiceCollection services)
    {
        return services.AddConsistencyMassTransitMessaging(cfg =>
        {
            cfg.UsingInMemory((context, busCfg) =>
            {
                busCfg.ConfigureEndpoints(context);
            });
        });
    }
}
