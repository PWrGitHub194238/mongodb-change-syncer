using MongoDbChangeSyncer.Messaging.Abstractions.Interfaces;
using MongoDbChangeSyncer.Messaging.MassTransit;
using MongoDbChangeSyncer.Data.DI;
using MongoDbChangeSyncer.Worker.Consumers;

using Microsoft.Extensions.DependencyInjection;

using MongoDB.Driver;

namespace MongoDbChangeSyncer.Worker.DI;

public static class ConsistencyWorkerExtensions
{
    public static IServiceCollection AddConsistencyWorker(
        this IServiceCollection services,
        IMongoClient client)
    {
        services.AddConsistencyMongodb(client);
        services.AddSingleton<IConsistencyMessageConsumer, ChangeStreamConsumer>();
        services.AddConsistencyMassTransitInMemoryMessaging();

        return services;
    }

    public static IServiceCollection AddConsistencyWorker(
        this IServiceCollection services,
        Func<IServiceProvider, IMongoClient> clientFactory)
    {
        services.AddConsistencyMongodb(clientFactory);
        services.AddSingleton<IConsistencyMessageConsumer, ChangeStreamConsumer>();
        services.AddConsistencyMassTransitInMemoryMessaging();

        return services;
    }
}
