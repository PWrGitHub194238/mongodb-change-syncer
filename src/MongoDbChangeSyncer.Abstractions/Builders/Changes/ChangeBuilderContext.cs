using MongoDB.Bson;
using MongoDB.Driver;

namespace MongoDbChangeSyncer.Abstractions.Builders.Changes;

public sealed record ChangeBuilderContext
{
    public Func<ChangeStreamDocument<BsonDocument>, bool>? ChangeApplicableFunc { get; init; }

    public required string TargetCollectionName { get; init; }

    public required Func<BsonDocument, BsonDocument> FilterDefinition { get; init; }

    public required Func<BsonDocument, BsonDocument[]> UpdateDefinition { get; init; }
}
