using MongoDbChangeSyncer.Core.Models;

namespace MongoDbChangeSyncer.Core.Abstractions;

/// <summary>
/// Holds the source database name for a consistency rule.
/// </summary>
/// <remarks>
/// <para>
/// Registered as a keyed singleton by <c>ForChangesFromDb()</c>.
/// Used by <c>MultipleTargetCollectionsBaseCreator</c> to provide the database name
/// to <c>IMultipleCollectionNameProvider.GetCollectionNamesAsync()</c>.
/// </para>
/// <para>
/// This is one of the loosely coupled configuration chunks that are assembled at runtime
/// using keyed service resolution.
/// </para>
/// </remarks>
internal sealed record SourceDatabaseOfChanges(SourceDatabaseName SourceDatabaseName);
