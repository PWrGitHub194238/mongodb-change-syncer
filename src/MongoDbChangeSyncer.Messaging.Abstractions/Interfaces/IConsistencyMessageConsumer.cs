using MongoDbChangeSyncer.Messaging.Abstractions.Messages;

namespace MongoDbChangeSyncer.Messaging.Abstractions.Interfaces;

public interface IConsistencyMessageConsumer
{
    Task ConsumeAsync(ChangeStreamMessage message, CancellationToken cancellationToken = default);
}
