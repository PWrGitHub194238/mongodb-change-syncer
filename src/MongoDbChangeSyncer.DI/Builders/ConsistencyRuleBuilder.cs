using MongoDbChangeSyncer.DI.Builders.SourceDatabase;

using Microsoft.Extensions.DependencyInjection;

namespace MongoDbChangeSyncer.DI.Builders;

/// <summary>
/// Entry point for the change syncer fluent API.
/// </summary>
/// <remarks>
/// <para>
/// The change syncer uses a fluent builder pattern that enforces a specific configuration order.
/// Each step in the chain registers keyed services with the rule name as the key, creating loosely
/// coupled configuration chunks that are resolved at runtime.
/// </para>
/// <para>
/// <b>Builder Chain Flow:</b>
/// <code>
/// AddConsistencyToolRule(ruleName)     // Entry point - establishes the rule name key
///     -> ForChangesFromDb(dbName)      // Registers: SourceDatabaseOfChanges (keyed by ruleName)
///     -> OnChange(collection, filters) // Registers: SourceChange (keyed by ruleName)
///     -> ForTargetDatabases(dbIds)     // Registers: TargetDatabaseForChanges[] (keyed by ruleName)
///     -> Change(context)               // Registers: TargetChangeDefinition (keyed by ruleName)
///     -> RunInBackground()             // Resolves all keyed services and starts the background service
/// </code>
/// </para>
/// <para>
/// <b>Keyed Services Architecture:</b>
/// All configuration components are registered as keyed services using the rule name.
/// This allows multiple independent rules to coexist, each with its own isolated configuration.
/// At runtime, <c>RunInBackground()</c> resolves all components by key and assembles the
/// complete configuration for the background service.
/// </para>
/// </remarks>
public static class ConsistencyRuleBuilder
{
    /// <summary>
    /// Creates a new consistency rule with the specified name.
    /// </summary>
    /// <param name="serviceCollection">The service collection to register services in.</param>
    /// <param name="ruleName">
    /// Unique name for this rule. Used as the key for all keyed service registrations
    /// throughout the builder chain, enabling multiple independent rules to coexist.
    /// </param>
    /// <returns>A builder to configure the source database.</returns>
    public static ForSourceDatabaseBuilder AddConsistencyToolRule(this IServiceCollection serviceCollection, string ruleName)
    {
        ArgumentNullException.ThrowIfNull(ruleName);

        return new ForSourceDatabaseBuilder(serviceCollection, ruleName);
    }
}
