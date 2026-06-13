using MongoDbChangeSyncer.DI.Builders.ChangeSources;
using MongoDbChangeSyncer.DI.Builders.SourceDatabase.ServiceRegistrations;
using MongoDbChangeSyncer.Core.Models;

using Microsoft.Extensions.DependencyInjection;

namespace MongoDbChangeSyncer.DI.Builders.SourceDatabase;

/// <summary>
/// Builder step for configuring the source database to watch for changes.
/// </summary>
/// <remarks>
/// <para>
/// This is the second step in the fluent builder chain. It registers <c>SourceDatabaseOfChanges</c>
/// as a keyed singleton service, which is later used by <c>IMultipleCollectionNameProvider</c>
/// implementations to discover target collections dynamically.
/// </para>
/// <para>
/// <b>Registered Services:</b>
/// <list type="bullet">
///   <item><c>SourceDatabaseOfChanges</c> - Keyed singleton containing the source database name</item>
/// </list>
/// </para>
/// </remarks>
public sealed class ForSourceDatabaseBuilder(IServiceCollection serviceCollection, string ruleName)
{
    /// <summary>
    /// Specifies the source database to watch for changes.
    /// </summary>
    /// <param name="sourceDatabaseName">Name of the MongoDB database containing the source collection.</param>
    /// <returns>A builder to configure the source collection and change filters.</returns>
    /// <remarks>
    /// Registers <c>SourceDatabaseOfChanges</c> as a keyed singleton with the rule name.
    /// This is resolved later by <c>MultipleTargetCollectionsBaseCreator</c> to provide
    /// the database name to <c>IMultipleCollectionNameProvider.GetCollectionNamesAsync()</c>.
    /// </remarks>
    public ForSourceChangeBuilder ForChangesFromDb(string sourceDatabaseName)
    {
        ArgumentNullException.ThrowIfNull(sourceDatabaseName);

        BaseCreator.Register(serviceCollection, ConsistencyRuleName.From(ruleName), SourceDatabaseName.From(sourceDatabaseName));

        return new ForSourceChangeBuilder(serviceCollection, ruleName, sourceDatabaseName);
    }
}
