using MongoDbChangeSyncer.Core.Abstractions;
using MongoDbChangeSyncer.Core.Models;

using Microsoft.Extensions.DependencyInjection;

namespace MongoDbChangeSyncer.DI.Builders.TargetDatabases.ServiceRegistrations;

/// <summary>
/// Registers target database configurations as keyed singleton services.
/// </summary>
/// <remarks>
/// <para>
/// Registers <c>TargetDatabaseForChanges</c> as a keyed singleton service.
/// Multiple calls with the same rule name register multiple services with the same key.
/// </para>
/// <para>
/// <b>Multiple Registrations Pattern:</b>
/// When <c>ForTargetDatabases("db1", "db2")</c> is called, this method is invoked twice,
/// registering two <c>TargetDatabaseForChanges</c> services with the same key.
/// Later, <c>GetKeyedServices&lt;TargetDatabaseForChanges&gt;(ruleName)</c> returns both.
/// </para>
/// <para>
/// Resolved by <c>TargetChangeDefinition</c> registration to include all target databases
/// in the change propagation.
/// </para>
/// </remarks>
internal static class BaseCreator
{
    public static void Register(
        IServiceCollection serviceCollection,
        ConsistencyRuleName ruleName,
        TargetDatabaseName targetDatabaseName)
    {
        ArgumentNullException.ThrowIfNull(serviceCollection);
        ArgumentNullException.ThrowIfNull(ruleName);
        ArgumentNullException.ThrowIfNull(targetDatabaseName);

        serviceCollection.AddKeyedSingleton(ruleName.Value, (_, _) => new TargetDatabaseForChanges(targetDatabaseName));
    }
}
