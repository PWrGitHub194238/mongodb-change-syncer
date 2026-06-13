using MongoDbChangeSyncer.Core.Abstractions;
using MongoDbChangeSyncer.Abstractions.Interfaces;
using MongoDbChangeSyncer.Core.Constants;
using MongoDbChangeSyncer.Messaging.Abstractions.Interfaces;
using MongoDbChangeSyncer.Messaging.Abstractions.Messages;
using MongoDbChangeSyncer.Data.Models;

using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

using MongoDB.Bson;
using MongoDB.Driver;

namespace MongoDbChangeSyncer.Core.BackgroundServices;

/// <summary>
/// Background service that listens to MongoDB change stream and publishes change events to the message queue.
/// </summary>
/// <remarks>
/// <para>
/// <b>Role in the Architecture:</b>
/// This service is the "publisher" side of the change syncer. It:
/// <list type="number">
///   <item>Listens to a MongoDB change stream on the configured source collection</item>
///   <item>Gathers all <c>TargetChangeDefinition</c>s assembled from the keyed services</item>
///   <item>For each change event, iterates through all definitions to generate update messages</item>
///   <item>Publishes <c>ChangeStreamMessage</c>s to the message queue (Azure Service Bus via MassTransit)</item>
/// </list>
/// The worker service (<c>ChangeStreamConsumer</c>) then consumes these messages and applies the updates.
/// </para>
/// <para>
/// <b>Configuration Assembly:</b>
/// The <c>documentTargetChangeDefinitions</c> collection contains all <c>TargetChangeDefinition</c>s
/// resolved from keyed services registered during the fluent API configuration.
/// Each definition includes:
/// <list type="bullet">
///   <item>Target databases (from <c>ForTargetDatabases()</c>)</item>
///   <item>Target collections (static or discovered dynamically)</item>
///   <item>Filter and update functions</item>
/// </list>
/// </para>
/// <para>
/// <b>Message Fan-Out:</b>
/// For each change event, the service creates a Cartesian product of:
/// <c>TargetDatabases x TargetCollections</c>
/// and publishes a separate message for each combination. This allows the worker to process
/// updates independently and in parallel across different databases and collections.
/// </para>
/// </remarks>
/// <param name="sourceChange">Source change configuration resolved from keyed services.</param>
/// <param name="documentTargetChangeDefinitions">All target change definitions for this rule.</param>
/// <param name="sourceDatabaseProvider">Provider to get the source MongoDB database.</param>
/// <param name="sourceCollectionProvider">Provider to get the source MongoDB collection.</param>
/// <param name="messagePublisher">Publisher for sending consistency messages.</param>
/// <param name="logger">Logger instance.</param>
internal sealed class ChangeStreamBackgroundService(
    SourceChange sourceChange,
    IReadOnlyCollection<TargetChangeDefinition> documentTargetChangeDefinitions,
    ISourceDatabaseProvider sourceDatabaseProvider,
    ISourceCollectionProvider sourceCollectionProvider,
    IConsistencyMessagePublisher messagePublisher,
    ILogger<ChangeStreamBackgroundService> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        ArgumentNullException.ThrowIfNull(sourceChange);
        ArgumentNullException.ThrowIfNull(documentTargetChangeDefinitions);

        var database = sourceDatabaseProvider.GetDatabase(DatabaseName.From(sourceChange.SourceDatabaseName.Value));
        var collection = sourceCollectionProvider.GetCollection(database, CollectionName.From(sourceChange.SourceCollectionName.Value));

        var pipeline =
            sourceChange.ChangeFilters is not null && sourceChange.ChangeFilters.Count > 0
                ? PipelineDefinition<ChangeStreamDocument<BsonDocument>, ChangeStreamDocument<BsonDocument>>.Create(sourceChange.ChangeFilters)
                : PipelineDefinition<ChangeStreamDocument<BsonDocument>, ChangeStreamDocument<BsonDocument>>.Create(Array.Empty<BsonDocument>());

        // TODO: Resume token persistence - persist the resume token to durable storage after each
        // successfully processed batch. On restart, use resumeAfter/startAfter to continue from the
        // last processed event instead of "now", preventing data loss during downtime.
        //
        // TODO: Reconnection resilience - if the cursor disconnects (network blip, primary election,
        // replica set reconfiguration), retry with exponential backoff and resume from the last token.
        // Currently the service just stops on any cursor failure.

        // Start watching the change stream with configured options (FullDocument = UpdateLookup)
        using var cursor = await collection.WatchAsync(pipeline, ChangeStreamConstants.DefaultChangeStreamOptions, stoppingToken);

        // Main processing loop - continues until cancellation is requested
        while (!stoppingToken.IsCancellationRequested && await cursor.MoveNextAsync(stoppingToken))
        {
            var batch = cursor.Current;

            // Process each change event from the MongoDB change stream
            foreach (var change in batch)
            {
                // Iterate through ALL TargetChangeDefinitions registered for this rule.
                // Each definition represents a different change propagation configuration
                // (potentially with different target collections, filters, or update logic).
                foreach (var documentTargetChangeDefinition in documentTargetChangeDefinitions)
                {
                    if (documentTargetChangeDefinition.ChangeApplicableFunc.IsSome &&
                        !documentTargetChangeDefinition.ChangeApplicableFunc.Value.Value(change))
                    {
                        logger.LogDebug(
                            "Change stream event not applicable for target collections {CollectionNames}. Skipping.",
                            string.Join(", ", documentTargetChangeDefinition.TargetCollectionNamesCollection.Select(c => c.Value)));
                        continue;
                    }

                    // For delete operations, FullDocument is null because the document no longer exists.
                    // In this case, we use DocumentKey which contains the _id of the deleted document.
                    // This allows consumers to handle deletes (e.g., clear references to deleted users).
                    // For insert/update/replace operations, FullDocument contains the complete document
                    // (ChangeStreamOptions.FullDocument = UpdateLookup is configured internally).
                    var document = change.FullDocument ?? change.DocumentKey;

                    if (document is null)
                    {
                        logger.LogWarning(
                            "Change stream event has neither FullDocument nor DocumentKey (operation type: {OperationType}). Skipping.",
                            change.OperationType);
                        continue;
                    }

                    var isDeleteOperation = change.OperationType == ChangeStreamOperationType.Delete;
                    if (isDeleteOperation)
                    {
                        logger.LogDebug(
                            "Processing delete operation for document {DocumentId}. Only _id is available for update pipeline.",
                            document["_id"]);
                    }

                    // Generate the MongoDB filter document to find the target document
                    var filterDocument = documentTargetChangeDefinition.DocumentFilterFunc.Value(document);
                    var filterDocumentJson = filterDocument?.ToJson() ?? "{}";

                    // Generate the MongoDB update pipeline from the changed document
                    var updatePipelineJson = documentTargetChangeDefinition.DocumentUpdateFunc.Value(document)?.ToJson() ?? "[]";

                    // TODO: Batch publishing - each TargetDatabase x TargetCollection combination publishes
                    // a separate message. For rules with many targets this can flood the bus.
                    // Consider batch publishing or fan-out optimization in the future.

                    // Fan-out: Create messages for each combination of TargetCollection x TargetDatabase.
                    // This allows the worker to process updates independently and potentially in parallel.
                    foreach (var targetCollectionName in documentTargetChangeDefinition.TargetCollectionNamesCollection)
                    {
                        foreach (var sourceChangeForTargetDatabase in documentTargetChangeDefinition.TargetDatabaseForChangesCollection)
                        {
                            try
                            {
                                logger.LogInformation(
                                    "Publishing change stream event for target database {TargetDatabaseId} on collection {CollectionName} with update pipeline: {UpdatePipeline}",
                                    sourceChangeForTargetDatabase.TargetDatabaseName.Value,
                                    targetCollectionName.Value,
                                    updatePipelineJson);

                                // Create the message to be consumed by ChangeStreamConsumer in the worker.
                                // Each message contains everything needed to apply the update:
                                // - Target database identifier (ClientId)
                                // - Target collection name
                                // - MongoDB filter document to find the target document
                                // - MongoDB update pipeline as JSON
                                var message = new ChangeStreamMessage
                                {
                                    ClientId = sourceChangeForTargetDatabase.TargetDatabaseName.Value,
                                    CollectionName = targetCollectionName.Value,
                                    FilterDocument = filterDocumentJson,
                                    UpdatePipeline = updatePipelineJson
                                };

                                await messagePublisher.PublishAsync(message, stoppingToken);
                            }
                            catch (Exception ex)
                            {
                                logger.LogError(ex, "Failed processing change stream event. Will continue listening.");
                            }
                        }
                    }
                }
            }
        }
    }
}
