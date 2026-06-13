using MongoDbChangeSyncer.Common.Types;
using MongoDbChangeSyncer.Core.Models;

namespace MongoDbChangeSyncer.Core.Abstractions;

/// <summary>
/// Complete definition of a change propagation rule.
/// </summary>
/// <remarks>
/// <para>
/// Registered as a keyed singleton service by <c>Change()</c> methods.
/// This is the assembled result of multiple loosely coupled configuration chunks.
/// </para>
/// <para>
/// <b>Assembly at Resolution Time:</b>
/// When this record is created (during service resolution), the factory function
/// gathers all related keyed services:
/// <list type="bullet">
///   <item><c>TargetDatabaseForChanges[]</c> - All target databases for the rule</item>
///   <item><c>TargetCollectionName[]</c> - Static collection names OR discovered dynamically</item>
/// </list>
/// </para>
/// <para>
/// <b>Used by Background Service:</b>
/// The <c>ChangeStreamBackgroundService</c> uses this definition to:
/// <list type="bullet">
///   <item>Check if a change is applicable (optional filter)</item>
///   <item>Generate the MongoDB filter for target documents</item>
///   <item>Generate the MongoDB update pipeline</item>
///   <item>Publish messages for each target database/collection combination</item>
/// </list>
/// </para>
/// </remarks>
/// <param name="ChangeApplicableFunc">Optional function to determine if a change should be processed. Null means always applicable.</param>
/// <param name="TargetDatabaseForChangesCollection">Target databases where changes will be propagated.</param>
/// <param name="TargetCollectionNamesCollection">Target collections in each database.</param>
/// <param name="DocumentFilterFunc">Function to generate MongoDB filter for affected documents.</param>
/// <param name="DocumentUpdateFunc">Function to generate MongoDB update pipeline.</param>
internal sealed record TargetChangeDefinition(
    Optional<ChangeApplicableFunc> ChangeApplicableFunc,
    IReadOnlyCollection<TargetDatabaseForChanges> TargetDatabaseForChangesCollection,
    IReadOnlyCollection<TargetCollectionName> TargetCollectionNamesCollection,
    DocumentFilterFunc DocumentFilterFunc,
    DocumentUpdateFunc DocumentUpdateFunc);
