using MongoDbChangeSyncer.Core.Abstractions;
using MongoDbChangeSyncer.Common.Types;
using MongoDbChangeSyncer.Core.Models;

using Microsoft.Extensions.DependencyInjection;

namespace MongoDbChangeSyncer.DI.Builders.Changes.ServiceRegistrations;

/// <summary>
/// Registers change definitions with static target collection names as keyed singleton services.
/// </summary>
/// <remarks>
/// <para>
/// Registers <c>TargetChangeDefinition</c> as a keyed singleton service. During resolution,
/// it retrieves all <c>TargetDatabaseForChanges</c> services registered with the same key,
/// demonstrating the loosely coupled configuration assembly.
/// </para>
/// <para>
/// <b>Resolution-Time Assembly:</b>
/// The <c>TargetChangeDefinition</c> factory function runs at resolution time (not registration time).
/// It calls <c>GetKeyedServices&lt;TargetDatabaseForChanges&gt;(ruleName)</c> to gather all
/// target databases, combining them with the static collection name, filter, and update logic.
/// </para>
/// </remarks>
internal static class BaseCreator
{
    public static void Register(
        IServiceCollection serviceCollection,
        ConsistencyRuleName ruleName,
        Optional<ChangeApplicableFunc> changeApplicableFunc,
        TargetCollectionName targetCollectionName,
        DocumentFilterFunc documentFilterFunc,
        DocumentUpdateFunc documentUpdateFunc)
    {
        ArgumentNullException.ThrowIfNull(serviceCollection);
        ArgumentNullException.ThrowIfNull(ruleName);
        ArgumentNullException.ThrowIfNull(targetCollectionName);
        ArgumentNullException.ThrowIfNull(documentFilterFunc);
        ArgumentNullException.ThrowIfNull(documentUpdateFunc);

        serviceCollection.AddKeyedSingleton(
            ruleName.Value,
            (sp, _) =>
            {
                // Resolve all target databases registered with the same rule name key
                var targetDatabaseForChangesCollection = sp.GetKeyedServices<TargetDatabaseForChanges>(ruleName.Value);

                return new TargetChangeDefinition(
                    changeApplicableFunc,
                    [.. targetDatabaseForChangesCollection],
                    [targetCollectionName],
                    documentFilterFunc,
                    documentUpdateFunc);
            });
    }
}
