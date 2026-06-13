using ValueOf;

namespace MongoDbChangeSyncer.Data.Models;

public sealed class CollectionName : ValueOf<string, CollectionName>
{
    protected override void Validate()
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(this.Value);
    }
}
