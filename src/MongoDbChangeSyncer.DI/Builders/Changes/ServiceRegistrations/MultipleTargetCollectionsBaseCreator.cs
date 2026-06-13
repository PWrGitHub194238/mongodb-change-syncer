using MongoDbChangeSyncer.Core.Abstractions;
using MongoDbChangeSyncer.Abstractions.Interfaces;
using MongoDbChangeSyncer.Common.Types;
using MongoDbChangeSyncer.Core.Models;

using Microsoft.Extensions.DependencyInjection;

namespace MongoDbChangeSyncer.DI.Builders.Changes.ServiceRegistrations;

/// <summary>
/// Registers change definitions with dynamic target collection discovery as keyed singleton services.
/// </summary>
/// <remarks>
/// <para>
/// Similar to <see cref="BaseCreator"/>, but uses <c>IMultipleCollectionNameProvider</c>
/// to discover target collections at resolution time instead of using static collection names.
/// </para>
/// <para>
/// <b>Resolution-Time Assembly (Loosely Coupled Chunks):</b>
/// The factory function demonstrates how the keyed services pattern enables loosely coupled
/// configuration. It resolves multiple components registered at different builder steps:
/// <list type="bullet">
///   <item><c>SourceDatabaseOfChanges</c> - Registered by <c>ForChangesFromDb()</c></item>
///   <item><c>IMultipleCollectionNameProvider</c> - Registered by <c>Change&lt;TProvider&gt;()</c></item>
///   <item><c>TargetDatabaseForChanges[]</c> - Registered by <c>ForTargetDatabases()</c></item>
/// </list>
/// All components are keyed by the same rule name, ensuring isolation between rules.
/// </para>
/// <para>
/// <b>Dynamic Collection Discovery:</b>
/// The provider's <c>GetCollectionNamesAsync()</c> receives the source database name,
/// allowing it to discover which collections need updates (e.g., all collections
/// containing audit info fields).
/// </para>
/// </remarks>
internal static class MultipleTargetCollectionsBaseCreator
{
    public static void Register(
        IServiceCollection serviceCollection,
        ConsistencyRuleName ruleName,
        Optional<ChangeApplicableFunc> changeApplicableFunc,
        DocumentFilterFunc documentFilterFunc,
        DocumentUpdateFunc documentUpdateFunc)
    {
        ArgumentNullException.ThrowIfNull(serviceCollection);
        ArgumentNullException.ThrowIfNull(ruleName);
        ArgumentNullException.ThrowIfNull(documentFilterFunc);
        ArgumentNullException.ThrowIfNull(documentUpdateFunc);

        serviceCollection.AddKeyedSingleton(
            ruleName.Value,
            (sp, _) =>
            {
                // Resolve the source database name registered by ForChangesFromDb()
                var sourceDatabaseOfChanges = sp.GetRequiredKeyedService<SourceDatabaseOfChanges>(ruleName.Value);

                // Resolve the collection name provider registered by Change<TProvider>()
                var collectionNameProvider = sp.GetRequiredKeyedService<IMultipleCollectionNameProvider>(ruleName.Value);

                // Resolve all target databases registered by ForTargetDatabases()
                var targetDatabaseForChangesCollection = sp.GetKeyedServices<TargetDatabaseForChanges>(ruleName.Value);

                // TODO: Collection discovery is one-shot at resolution time. If new collections are
                // created after the service starts, they won't be included until service restart.
                // Consider periodic refresh or per-event discovery in the future.
                var targetCollectionNames = collectionNameProvider
                    .GetCollectionNamesAsync(sourceDatabaseOfChanges.SourceDatabaseName.Value)
                    .GetAwaiter()
                    .GetResult()
                    .Select(TargetCollectionName.From);

                return new TargetChangeDefinition(
                    changeApplicableFunc,
                    [.. targetDatabaseForChangesCollection],
                    [.. targetCollectionNames],
                    documentFilterFunc,
                    documentUpdateFunc);
            });
    }
}
