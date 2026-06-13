using MongoDbChangeSyncer.Data.Abstractions.Interfaces;

using Microsoft.Extensions.DependencyInjection;

using MongoDB.Driver;

namespace MongoDbChangeSyncer.Data.DI;

public static class ConsistencyMongoDbExtensions
{
    public static IServiceCollection AddConsistencyMongodb(
        this IServiceCollection services,
        IMongoClient client)
    {
        services.AddSingleton(client);
        services.AddSingleton<ISourceDatabaseProvider, MongoSourceDatabaseProvider>();
        services.AddSingleton<ISourceCollectionProvider, MongoSourceCollectionProvider>();
        services.AddSingleton<ITargetCollectionProvider, MongoTargetCollectionProvider>();

        return services;
    }

    public static IServiceCollection AddConsistencyMongodb(
        this IServiceCollection services,
        Func<IServiceProvider, IMongoClient> clientFactory)
    {
        services.AddSingleton(clientFactory);
        services.AddSingleton<ISourceDatabaseProvider, MongoSourceDatabaseProvider>();
        services.AddSingleton<ISourceCollectionProvider, MongoSourceCollectionProvider>();
        services.AddSingleton<ITargetCollectionProvider, MongoTargetCollectionProvider>();

        return services;
    }
}
