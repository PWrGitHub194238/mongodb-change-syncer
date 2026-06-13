namespace MongoDbChangeSyncer.Messaging.Abstractions.Messages;

public sealed record ChangeStreamMessage
{
    public required string ClientId { get; init; }

    public required string CollectionName { get; init; }

    public required string FilterDocument { get; init; }

    public required string UpdatePipeline { get; init; }
}
