using MongoDbChangeSyncer.DI.Builders.Changes;
using MongoDbChangeSyncer.DI.Builders.TargetDatabases.ServiceRegistrations;
using MongoDbChangeSyncer.Core.Models;

using Microsoft.Extensions.DependencyInjection;

namespace MongoDbChangeSyncer.DI.Builders.TargetDatabases;

/// <summary>
/// Builder step for configuring target databases where changes will be propagated.
/// </summary>
/// <remarks>
/// <para>
/// This is the fourth step in the fluent builder chain. It registers one or more
/// <c>TargetDatabaseForChanges</c> as keyed singleton services. Multiple registrations
/// with the same key are supported - they will all be resolved as a collection.
/// </para>
/// <para>
/// <b>Registered Services:</b>
/// <list type="bullet">
///   <item><c>TargetDatabaseForChanges</c> - One keyed singleton service per target database</item>
/// </list>
/// </para>
/// <para>
/// <b>Multiple Registrations Pattern:</b>
/// When <c>ForTargetDatabases("db1", "db2", "db3")</c> is called, three separate
/// <c>TargetDatabaseForChanges</c> services are registered with the same rule name key.
/// Later, <c>GetKeyedServices&lt;TargetDatabaseForChanges&gt;(ruleName)</c> resolves all of them.
/// </para>
/// </remarks>
public sealed class ForTargetDatabaseBuilder(IServiceCollection serviceCollection, string ruleName)
{
    /// <summary>
    /// Specifies a single target database where changes will be propagated.
    /// </summary>
    /// <param name="targetDatabaseId">The target database identifier (e.g., client ID).</param>
    /// <returns>A builder to configure the change definitions.</returns>
    public ChangeBuilder ForTargetDatabase(string targetDatabaseId)
    {
        ArgumentNullException.ThrowIfNull(targetDatabaseId);

        BaseCreator.Register(serviceCollection, ConsistencyRuleName.From(ruleName), TargetDatabaseName.From(targetDatabaseId));

        return new ChangeBuilder(serviceCollection, ruleName);
    }

    /// <summary>
    /// Specifies multiple target databases where changes will be propagated.
    /// </summary>
    /// <param name="targetDatabaseIds">The target database identifiers (e.g., client IDs).</param>
    /// <returns>A builder to configure the change definitions.</returns>
    /// <remarks>
    /// Each database ID is registered as a separate keyed service with the same rule name.
    /// At runtime, all are resolved together using <c>GetKeyedServices</c>.
    /// </remarks>
    public ChangeBuilder ForTargetDatabases(params string[] targetDatabaseIds)
    {
        ArgumentNullException.ThrowIfNull(targetDatabaseIds);

        foreach (var targetDatabaseId in targetDatabaseIds)
        {
            BaseCreator.Register(serviceCollection, ConsistencyRuleName.From(ruleName), TargetDatabaseName.From(targetDatabaseId));
        }

        return new ChangeBuilder(serviceCollection, ruleName);
    }
}
