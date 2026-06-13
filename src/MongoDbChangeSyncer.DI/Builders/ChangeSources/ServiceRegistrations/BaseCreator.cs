using MongoDbChangeSyncer.Core.Abstractions;
using MongoDbChangeSyncer.Core.Models;

using Microsoft.Extensions.DependencyInjection;

using MongoDB.Bson;

namespace MongoDbChangeSyncer.DI.Builders.ChangeSources.ServiceRegistrations;

/// <summary>
/// Registers the source change configuration as a keyed singleton service.
/// </summary>
/// <remarks>
/// <para>
/// Registers <c>SourceChange</c> containing all information needed to set up the change stream:
/// database name, collection name, and optional aggregation pipeline filters.
/// </para>
/// <para>
/// Resolved by <c>RunInBackground()</c> to configure the <c>ChangeStreamBackgroundService</c>.
/// </para>
/// </remarks>
internal static class BaseCreator
{
    public static void Register(
        IServiceCollection serviceCollection,
        ConsistencyRuleName ruleName,
        SourceDatabaseName sourceDatabaseName,
        SourceCollectionName sourceCollectionName,
        params BsonDocument[] changeFilter)
    {
        ArgumentNullException.ThrowIfNull(serviceCollection);
        ArgumentNullException.ThrowIfNull(changeFilter);
        ArgumentNullException.ThrowIfNull(ruleName);

        serviceCollection.AddKeyedSingleton(
            ruleName.Value,
            (_, _) => new SourceChange(
                ruleName,
                sourceDatabaseName,
                sourceCollectionName,
                changeFilter));
    }
}
