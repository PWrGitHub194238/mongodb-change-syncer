using MongoDbChangeSyncer.Core.Models;

namespace MongoDbChangeSyncer.Core.Abstractions;

/// <summary>
/// Holds a target database identifier where changes will be propagated.
/// </summary>
/// <remarks>
/// <para>
/// Registered as a keyed scoped service by <c>ForTargetDatabase()</c> or <c>ForTargetDatabases()</c>.
/// Multiple instances can be registered with the same key when multiple target databases are specified.
/// </para>
/// <para>
/// Resolved by <c>TargetChangeDefinition</c> registration using <c>GetKeyedServices</c>
/// to gather all target databases for a rule.
/// </para>
/// <para>
/// This is one of the loosely coupled configuration chunks that are assembled at runtime
/// using keyed service resolution.
/// </para>
/// </remarks>
internal sealed record TargetDatabaseForChanges(TargetDatabaseName TargetDatabaseName);
