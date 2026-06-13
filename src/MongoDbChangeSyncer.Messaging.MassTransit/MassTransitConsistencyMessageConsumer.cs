using MongoDbChangeSyncer.Messaging.Abstractions.Interfaces;
using MongoDbChangeSyncer.Messaging.Abstractions.Messages;

using MassTransit;

namespace MongoDbChangeSyncer.Messaging.MassTransit;

public sealed class MassTransitConsistencyMessageConsumer(
    IConsistencyMessageConsumer consumer) : IConsumer<ChangeStreamMessage>
{
    public Task Consume(ConsumeContext<ChangeStreamMessage> context)
    {
        return consumer.ConsumeAsync(context.Message, context.CancellationToken);
    }
}
