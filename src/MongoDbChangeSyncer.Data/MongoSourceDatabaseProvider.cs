using MongoDbChangeSyncer.Data.Abstractions.Interfaces;
using MongoDbChangeSyncer.Data.Models;

using MongoDB.Driver;

namespace MongoDbChangeSyncer.Data;

public sealed class MongoSourceDatabaseProvider(IMongoClient client) : ISourceDatabaseProvider
{
    public IMongoDatabase GetDatabase(DatabaseName databaseName)
    {
        return client.GetDatabase(databaseName.Value);
    }
}
