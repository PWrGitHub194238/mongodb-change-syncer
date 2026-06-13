using MongoDbChangeSyncer.Messaging.Abstractions.Interfaces;
using MongoDbChangeSyncer.Messaging.Abstractions.Messages;
using MongoDbChangeSyncer.Data.Abstractions.Interfaces;
using MongoDbChangeSyncer.Data.Models;

using Microsoft.Extensions.Logging;

using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Driver;

namespace MongoDbChangeSyncer.Worker.Consumers;

/// <summary>
/// Consumer that applies change stream updates to target collections.
/// </summary>
public sealed class ChangeStreamConsumer(
    ITargetCollectionProvider targetCollectionProvider,
    ILogger<ChangeStreamConsumer> logger) : IConsistencyMessageConsumer
{
    public async Task ConsumeAsync(ChangeStreamMessage message, CancellationToken cancellationToken = default)
    {
        var collection = targetCollectionProvider.GetCollection(
            DatabaseName.From(message.ClientId),
            CollectionName.From(message.CollectionName));

        var filterDocument = BsonSerializer.Deserialize<BsonDocument>(message.FilterDocument);

        var updatePipeline = PipelineDefinition<BsonDocument, BsonDocument>.Create(
            BsonSerializer.Deserialize<BsonDocument[]>(message.UpdatePipeline)
            .Select(stageDoc => new BsonDocumentPipelineStageDefinition<BsonDocument, BsonDocument>(stageDoc)));

        logger.LogInformation(
            "Applying {Update} with filter {Filter} to collection {CollectionName} in database {DatabaseName} for client {ClientId}",
            message.UpdatePipeline,
            message.FilterDocument,
            message.CollectionName,
            message.ClientId,
            message.ClientId);

        await collection.UpdateOneAsync(
            filter: filterDocument,
            update: updatePipeline,
            options: new UpdateOptions
            {
                IsUpsert = false
            },
            cancellationToken: cancellationToken);
    }
}
