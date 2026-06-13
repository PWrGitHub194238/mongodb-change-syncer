using MongoDbChangeSyncer.Messaging.Abstractions.Interfaces;

using Microsoft.Extensions.DependencyInjection;

namespace MongoDbChangeSyncer.Messaging.DI;

public static class ConsistencyMessagingExtensions
{
    public static IServiceCollection AddConsistencyMessaging<TPublisher>(this IServiceCollection services)
        where TPublisher : class, IConsistencyMessagePublisher
    {
        services.AddSingleton<IConsistencyMessagePublisher, TPublisher>();
        return services;
    }

    public static IServiceCollection AddConsistencyMessaging<TPublisher, TConsumer>(this IServiceCollection services)
        where TPublisher : class, IConsistencyMessagePublisher
        where TConsumer : class, IConsistencyMessageConsumer
    {
        services.AddSingleton<IConsistencyMessagePublisher, TPublisher>();
        services.AddSingleton<IConsistencyMessageConsumer, TConsumer>();
        return services;
    }
}
