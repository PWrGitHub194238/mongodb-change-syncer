using MongoDbChangeSyncer.DI.Builders.ChangeSources.ServiceRegistrations;
using MongoDbChangeSyncer.DI.Builders.TargetDatabases;
using MongoDbChangeSyncer.Core.Models;

using Microsoft.Extensions.DependencyInjection;

using MongoDB.Bson;

namespace MongoDbChangeSyncer.DI.Builders.ChangeSources;

/// <summary>
/// Builder step for configuring the source collection and change stream filters.
/// </summary>
/// <remarks>
/// <para>
/// This is the third step in the fluent builder chain. It registers <c>SourceChange</c>
/// as a keyed singleton service containing all information needed to set up the change stream.
/// </para>
/// <para>
/// <b>Registered Services:</b>
/// <list type="bullet">
///   <item><c>SourceChange</c> - Keyed singleton service containing source database, collection, and filters</item>
/// </list>
/// </para>
/// </remarks>
public sealed class ForSourceChangeBuilder(IServiceCollection serviceCollection, string ruleName, string databaseName)
{
    /// <summary>
    /// Specifies the source collection to watch and optional change stream filters.
    /// </summary>
    /// <param name="sourceCollectionName">The name of the MongoDB collection to watch for changes.</param>
    /// <param name="changeFilters">
    /// Optional MongoDB aggregation pipeline filters to apply to the change stream.
    /// Use these to filter which changes trigger the consistency updates.
    /// </param>
    /// <returns>A builder to configure target databases.</returns>
    /// <remarks>
    /// <para>
    /// Registers <c>SourceChange</c> as a keyed singleton service with the rule name.
    /// This is resolved by <c>RunInBackground()</c> to configure the change stream listener.
    /// </para>
    /// <para>
    /// <b>Note:</b> ChangeStreamOptions are configured internally with <c>FullDocument = UpdateLookup</c>
    /// to ensure the full document is always available for update pipeline generation.
    /// </para>
    /// </remarks>
    public ForTargetDatabaseBuilder OnChange(string sourceCollectionName, params BsonDocument[] changeFilters)
    {
        ArgumentNullException.ThrowIfNull(sourceCollectionName);
        ArgumentNullException.ThrowIfNull(changeFilters);

        BaseCreator.Register(
            serviceCollection,
            ConsistencyRuleName.From(ruleName),
            SourceDatabaseName.From(databaseName),
            SourceCollectionName.From(sourceCollectionName),
            changeFilters);

        return new ForTargetDatabaseBuilder(serviceCollection, ruleName);
    }
}
