using MongoDbChangeSyncer.Core.Abstractions;

using Microsoft.Extensions.DependencyInjection;

namespace MongoDbChangeSyncer.DI.Builders;

/// <summary>
/// Final builder step that assembles all configuration and starts the background service.
/// </summary>
/// <remarks>
/// <para>
/// This is the final step in the fluent builder chain. It resolves all previously registered
/// keyed services and assembles them into a complete configuration for the background service.
/// </para>
/// <para>
/// <b>Resolution Flow:</b>
/// <code>
/// RunInBackground()
///   -> Resolve SourceChange (keyed by ruleName)
///   -> Resolve all TargetChangeDefinition[] (keyed by ruleName)
///       -> Each TargetChangeDefinition internally resolves:
///           -> TargetDatabaseForChanges[] (keyed by ruleName)
///           -> SourceDatabaseOfChanges (keyed by ruleName) [for dynamic collections]
///           -> IMultipleCollectionNameProvider (keyed by ruleName) [for dynamic collections]
///   -> Register ChangeStreamBackgroundService with resolved configuration
/// </code>
/// </para>
/// <para>
/// <b>Keyed Services Pattern:</b>
/// All components are resolved using the rule name as the key. This allows multiple
/// independent rules to coexist without interference, each with its own isolated
/// configuration stored in the DI container.
/// </para>
/// </remarks>
public sealed class ConsistencyRuleOutputBuilder(IServiceCollection serviceCollection, string ruleName)
{
    /// <summary>
    /// Finalizes the configuration and registers the background service.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Resolves all keyed services registered throughout the builder chain and
    /// creates a <c>ChangeStreamBackgroundService</c> with the assembled configuration.
    /// </para>
    /// <para>
    /// The background service will start listening to the MongoDB change stream
    /// and propagate changes to all configured target databases and collections.
    /// </para>
    /// </remarks>
    public void RunInBackground()
    {
        ArgumentNullException.ThrowIfNull(serviceCollection);
        ArgumentNullException.ThrowIfNull(ruleName);

        ConsistencyDI.RegisterStreamBackgroundService(
            serviceCollection,
            sp => sp.GetRequiredKeyedService<SourceChange>(ruleName),
            sp =>
            {
                var definitionsProviders = sp.GetKeyedServices<TargetChangeDefinition>(ruleName);
                return [.. definitionsProviders];
            });
    }
}
