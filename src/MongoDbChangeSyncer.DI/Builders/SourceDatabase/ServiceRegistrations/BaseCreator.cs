using MongoDbChangeSyncer.Core.Abstractions;
using MongoDbChangeSyncer.Core.Models;

using Microsoft.Extensions.DependencyInjection;

namespace MongoDbChangeSyncer.DI.Builders.SourceDatabase.ServiceRegistrations;

/// <summary>
/// Registers the source database configuration as a keyed singleton service.
/// </summary>
/// <remarks>
/// <para>
/// Registers <c>SourceDatabaseOfChanges</c> as a keyed singleton with the rule name.
/// This is used later by <c>MultipleTargetCollectionsBaseCreator</c> to provide
/// the database name to <c>IMultipleCollectionNameProvider</c> for dynamic collection discovery.
/// </para>
/// <para>
/// Singleton lifetime is appropriate because the source database name is constant
/// for the lifetime of the rule and doesn't depend on request scope.
/// </para>
/// </remarks>
internal static class BaseCreator
{
    public static void Register(
        IServiceCollection serviceCollection,
        ConsistencyRuleName ruleName,
        SourceDatabaseName sourceDatabaseName)
    {
        ArgumentNullException.ThrowIfNull(serviceCollection);
        ArgumentNullException.ThrowIfNull(ruleName);
        ArgumentNullException.ThrowIfNull(sourceDatabaseName);

        serviceCollection.AddKeyedSingleton(ruleName.Value, (_, _) => new SourceDatabaseOfChanges(sourceDatabaseName));
    }
}
