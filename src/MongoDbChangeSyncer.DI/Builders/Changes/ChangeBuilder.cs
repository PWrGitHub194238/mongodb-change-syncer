using MongoDbChangeSyncer.Abstractions.Builders.Changes;
using MongoDbChangeSyncer.Abstractions.Interfaces;
using MongoDbChangeSyncer.Common.Types;
using MongoDbChangeSyncer.DI.Builders.Changes.ServiceRegistrations;
using MongoDbChangeSyncer.Core.Models;

using Microsoft.Extensions.DependencyInjection;

namespace MongoDbChangeSyncer.DI.Builders.Changes;

/// <summary>
/// Builder step for configuring change definitions (filter and update logic).
/// </summary>
/// <remarks>
/// <para>
/// This is the fifth step in the fluent builder chain. It registers <c>TargetChangeDefinition</c>
/// as a keyed singleton service. The definition includes filter logic, update pipeline, and
/// resolves previously registered target databases.
/// </para>
/// <para>
/// <b>Registered Services:</b>
/// <list type="bullet">
///   <item><c>TargetChangeDefinition</c> - Keyed singleton service containing the complete change definition</item>
///   <item><c>IMultipleCollectionNameProvider</c> - (Optional) Keyed singleton service for dynamic collection discovery</item>
/// </list>
/// </para>
/// <para>
/// <b>Static vs Dynamic Target Collections:</b>
/// <list type="bullet">
///   <item><c>Change(ChangeBuilderContext)</c> - Uses a static target collection name</item>
///   <item><c>Change&lt;TProvider&gt;(DynamicTargetChangeBuilderContext)</c> - Uses a provider to discover collections at runtime</item>
/// </list>
/// </para>
/// <para>
/// <b>Resolution at Registration Time:</b>
/// When <c>TargetChangeDefinition</c> is resolved, it uses <c>GetKeyedServices</c> to retrieve
/// all <c>TargetDatabaseForChanges</c> registered with the same rule name, assembling the
/// complete configuration from the loosely coupled chunks.
/// </para>
/// </remarks>
public sealed class ChangeBuilder(IServiceCollection serviceCollection, string ruleName)
{
    internal IServiceCollection ServiceCollection => serviceCollection;

    internal string RuleName => ruleName;

    /// <summary>
    /// Defines a change with a static target collection name.
    /// </summary>
    /// <param name="changeBuilderContext">The change definition context.</param>
    /// <returns>A builder to finalize the rule configuration.</returns>
    public ConsistencyRuleOutputBuilder Change(ChangeBuilderContext changeBuilderContext)
    {
        ArgumentNullException.ThrowIfNull(changeBuilderContext);

        BaseCreator.Register(
            serviceCollection,
            ConsistencyRuleName.From(ruleName),
            changeBuilderContext.ChangeApplicableFunc is not null ? Optional<ChangeApplicableFunc>.Some(ChangeApplicableFunc.From(changeBuilderContext.ChangeApplicableFunc)) : Optional<ChangeApplicableFunc>.None,
            TargetCollectionName.From(changeBuilderContext.TargetCollectionName),
            DocumentFilterFunc.From(changeBuilderContext.FilterDefinition),
            DocumentUpdateFunc.From(changeBuilderContext.UpdateDefinition));

        return new ConsistencyRuleOutputBuilder(serviceCollection, ruleName);
    }

    /// <summary>
    /// Defines a change with dynamic target collection discovery.
    /// </summary>
    /// <typeparam name="TMultipleCollectionNameProvider">
    /// The provider type that discovers target collections at runtime.
    /// Must implement <see cref="IMultipleCollectionNameProvider"/>.
    /// </typeparam>
    /// <param name="change">The dynamic change definition context.</param>
    /// <returns>A builder to finalize the rule configuration.</returns>
    /// <remarks>
    /// <para>
    /// The provider is registered as a keyed singleton service with the rule name.
    /// At runtime, <c>MultipleTargetCollectionsBaseCreator</c> resolves the provider
    /// and calls <c>GetCollectionNamesAsync(sourceDatabaseName)</c> to discover
    /// target collections dynamically.
    /// </para>
    /// <para>
    /// The source database name is obtained from the previously registered
    /// <c>SourceDatabaseOfChanges</c> keyed service, demonstrating how the
    /// loosely coupled configuration chunks work together.
    /// </para>
    /// </remarks>
    public ConsistencyRuleOutputBuilder Change<TMultipleCollectionNameProvider>(DynamicTargetChangeBuilderContext change)
        where TMultipleCollectionNameProvider : class, IMultipleCollectionNameProvider
    {
        ArgumentNullException.ThrowIfNull(change);

        serviceCollection.AddKeyedSingleton<IMultipleCollectionNameProvider, TMultipleCollectionNameProvider>(ruleName);

        MultipleTargetCollectionsBaseCreator.Register(
            serviceCollection,
            ConsistencyRuleName.From(ruleName),
            change.ChangeApplicableFunc is not null ? Optional<ChangeApplicableFunc>.Some(ChangeApplicableFunc.From(change.ChangeApplicableFunc)) : Optional<ChangeApplicableFunc>.None,
            DocumentFilterFunc.From(change.FilterDefinition),
            DocumentUpdateFunc.From(change.UpdateDefinition));

        return new ConsistencyRuleOutputBuilder(serviceCollection, ruleName);
    }

    /// <summary>
    /// Defines multiple changes with static target collection names.
    /// </summary>
    /// <param name="changes">The change definition contexts.</param>
    /// <returns>A builder to finalize the rule configuration.</returns>
    public ConsistencyRuleOutputBuilder Changes(params ChangeBuilderContext[] changes)
    {
        ArgumentNullException.ThrowIfNull(changes);

        foreach (var change in changes)
        {
            BaseCreator.Register(
                serviceCollection,
                ConsistencyRuleName.From(ruleName),
                change.ChangeApplicableFunc is not null ? Optional<ChangeApplicableFunc>.Some(ChangeApplicableFunc.From(change.ChangeApplicableFunc)) : Optional<ChangeApplicableFunc>.None,
                TargetCollectionName.From(change.TargetCollectionName),
                DocumentFilterFunc.From(change.FilterDefinition),
                DocumentUpdateFunc.From(change.UpdateDefinition));
        }

        return new ConsistencyRuleOutputBuilder(serviceCollection, ruleName);
    }

    /// <summary>
    /// Defines multiple changes with dynamic target collection discovery.
    /// </summary>
    /// <typeparam name="TMultipleCollectionNameProvider">
    /// The provider type that discovers target collections at runtime.
    /// </typeparam>
    /// <param name="changes">The dynamic change definition contexts.</param>
    /// <returns>A builder to finalize the rule configuration.</returns>
    public ConsistencyRuleOutputBuilder Changes<TMultipleCollectionNameProvider>(params DynamicTargetChangeBuilderContext[] changes)
        where TMultipleCollectionNameProvider : class, IMultipleCollectionNameProvider
    {
        ArgumentNullException.ThrowIfNull(changes);

        serviceCollection.AddKeyedSingleton<IMultipleCollectionNameProvider, TMultipleCollectionNameProvider>(ruleName);

        foreach (var change in changes)
        {
            MultipleTargetCollectionsBaseCreator.Register(
                serviceCollection,
                ConsistencyRuleName.From(ruleName),
                change.ChangeApplicableFunc is not null ? Optional<ChangeApplicableFunc>.Some(ChangeApplicableFunc.From(change.ChangeApplicableFunc)) : Optional<ChangeApplicableFunc>.None,
                DocumentFilterFunc.From(change.FilterDefinition),
                DocumentUpdateFunc.From(change.UpdateDefinition));
        }

        return new ConsistencyRuleOutputBuilder(serviceCollection, ruleName);
    }
}
