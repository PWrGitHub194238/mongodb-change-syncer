using MongoDbChangeSyncer.Core.Abstractions;
using MongoDbChangeSyncer.Abstractions.Interfaces;
using MongoDbChangeSyncer.Core.BackgroundServices;
using MongoDbChangeSyncer.Messaging.Abstractions.Interfaces;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace MongoDbChangeSyncer.DI;

/// <summary>
/// DI registration helpers for the change syncer background service.
/// </summary>
/// <remarks>
/// <para>
/// <b>Background Service Registration:</b>
/// The <c>ChangeStreamBackgroundService</c> is registered as a hosted service that:
/// <list type="bullet">
///   <item>Creates a new scope for each background service instance</item>
///   <item>Resolves the <c>SourceChange</c> configuration from keyed services</item>
///   <item>Resolves all <c>TargetChangeDefinition</c>s from keyed services</item>
///   <item>Starts listening to the MongoDB change stream</item>
/// </list>
/// </para>
/// <para>
/// <b>Keyed Service Resolution:</b>
/// The <c>configurationProviderFunc</c> parameter uses <c>GetKeyedServices</c> to gather
/// all <c>TargetChangeDefinition</c>s registered with the same rule name key.
/// This is the final assembly point where all the loosely coupled configuration chunks
/// come together.
/// </para>
/// </remarks>
public static class ConsistencyDI
{
    /// <summary>
    /// Registers the change stream background service using non-keyed service resolution.
    /// </summary>
    /// <param name="serviceCollection">The service collection to register services in.</param>
    /// <remarks>
    /// This method is for scenarios where services are not registered with keys.
    /// For the fluent API, use <see cref="RegisterStreamBackgroundService"/> instead.
    /// </remarks>
    public static void UseStreamBackgroundService(
        this IServiceCollection serviceCollection)
    {
        static SourceChange sourceChangeProviderFunc(IServiceProvider sp) => sp.GetRequiredService<SourceChange>();
        static IReadOnlyCollection<TargetChangeDefinition> configurationProviderFunc(IServiceProvider sp)
        {
            var definitionsProviders = sp.GetRequiredService<IEnumerable<TargetChangeDefinition>>();
            return definitionsProviders is null
                ? []
                : definitionsProviders.ToList();
        }

        serviceCollection.AddSingleton<IHostedService>(sp =>
        {
            var scopeFactory = sp.GetRequiredService<IServiceScopeFactory>();
            var logger = sp.GetRequiredService<ILogger<ScopedHostedService<ChangeStreamBackgroundService>>>();
            var hostedServiceFactory = new Func<IServiceProvider, ChangeStreamBackgroundService>(
            scopedSp => new ChangeStreamBackgroundService(
                sourceChangeProviderFunc(scopedSp),
                configurationProviderFunc(scopedSp),
                scopedSp.GetRequiredService<ISourceDatabaseProvider>(),
                scopedSp.GetRequiredService<ISourceCollectionProvider>(),
                scopedSp.GetRequiredService<IConsistencyMessagePublisher>(),
                scopedSp.GetRequiredService<ILogger<ChangeStreamBackgroundService>>()));

            return ActivatorUtilities.CreateInstance<ScopedHostedService<ChangeStreamBackgroundService>>(
                sp, scopeFactory, hostedServiceFactory, logger);
        });
    }

    /// <summary>
    /// Registers the change stream background service with keyed service resolution.
    /// </summary>
    /// <param name="serviceCollection">The service collection.</param>
    /// <param name="sourceChangeProviderFunc">
    /// Function to resolve <c>SourceChange</c> from keyed services.
    /// </param>
    /// <param name="configurationProviderFunc">
    /// Function to resolve all <c>TargetChangeDefinition</c>s from keyed services.
    /// </param>
    /// <remarks>
    /// <para>
    /// Called by <c>ConsistencyRuleOutputBuilder.RunInBackground()</c> to register the
    /// background service with functions that resolve keyed services by rule name.
    /// </para>
    /// <para>
    /// <b>Scoped Execution:</b>
    /// The background service is wrapped in <c>ScopedHostedService</c> which creates
    /// a new DI scope for each execution. This ensures that scoped services (like
    /// <c>TargetChangeDefinition</c>s) are properly resolved and disposed.
    /// </para>
    /// </remarks>
    internal static void RegisterStreamBackgroundService(
        IServiceCollection serviceCollection,
        Func<IServiceProvider, SourceChange> sourceChangeProviderFunc,
        Func<IServiceProvider, IReadOnlyCollection<TargetChangeDefinition>> configurationProviderFunc)
    {
        serviceCollection.AddSingleton<IHostedService>(sp =>
        {
            var scopeFactory = sp.GetRequiredService<IServiceScopeFactory>();
            var logger = sp.GetRequiredService<ILogger<ScopedHostedService<ChangeStreamBackgroundService>>>();

            // Factory function that creates the background service within a scope.
            // This is called by ScopedHostedService when it creates a new scope.
            var hostedServiceFactory = new Func<IServiceProvider, ChangeStreamBackgroundService>(
                scopedSp => new ChangeStreamBackgroundService(
                    sourceChangeProviderFunc(scopedSp),    // Resolve SourceChange (keyed by ruleName)
                    configurationProviderFunc(scopedSp),   // Resolve all TargetChangeDefinitions (keyed by ruleName)
                    scopedSp.GetRequiredService<ISourceDatabaseProvider>(),
                    scopedSp.GetRequiredService<ISourceCollectionProvider>(),
                    scopedSp.GetRequiredService<IConsistencyMessagePublisher>(),
                    scopedSp.GetRequiredService<ILogger<ChangeStreamBackgroundService>>()));

            return ActivatorUtilities.CreateInstance<ScopedHostedService<ChangeStreamBackgroundService>>(
                sp, scopeFactory, hostedServiceFactory, logger);
        });
    }
}
