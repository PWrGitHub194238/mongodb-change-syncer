using MongoDbChangeSyncer.Messaging.Abstractions.Messages;

namespace MongoDbChangeSyncer.Messaging.Abstractions.Interfaces;

public interface IConsistencyMessagePublisher
{
    Task PublishAsync(ChangeStreamMessage message, CancellationToken cancellationToken = default);
}
