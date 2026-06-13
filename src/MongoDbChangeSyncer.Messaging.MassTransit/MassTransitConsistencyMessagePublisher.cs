using MongoDbChangeSyncer.Messaging.Abstractions.Interfaces;
using MongoDbChangeSyncer.Messaging.Abstractions.Messages;

using MassTransit;

namespace MongoDbChangeSyncer.Messaging.MassTransit;

public sealed class MassTransitConsistencyMessagePublisher(
    IPublishEndpoint publishEndpoint) : IConsistencyMessagePublisher
{
    public Task PublishAsync(ChangeStreamMessage message, CancellationToken cancellationToken = default)
    {
        return publishEndpoint.Publish(message, cancellationToken);
    }
}
