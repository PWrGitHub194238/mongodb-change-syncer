using ValueOf;

namespace MongoDbChangeSyncer.Data.Models;

public sealed class DatabaseName : ValueOf<string, DatabaseName>
{
    protected override void Validate()
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(this.Value);
    }
}
