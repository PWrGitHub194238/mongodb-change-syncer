using MongoDbChangeSyncer.Core.Models;

using MongoDB.Bson;

namespace MongoDbChangeSyncer.Core.Abstractions;

internal sealed record SourceChange(
    ConsistencyRuleName ConsistencyRuleName,
    SourceDatabaseName SourceDatabaseName,
    SourceCollectionName SourceCollectionName,
    IReadOnlyCollection<BsonDocument> ChangeFilters);
