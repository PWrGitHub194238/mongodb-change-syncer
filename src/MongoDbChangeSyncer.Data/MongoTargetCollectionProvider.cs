using MongoDbChangeSyncer.Data.Abstractions.Interfaces;
using MongoDbChangeSyncer.Data.Models;

using MongoDB.Bson;
using MongoDB.Driver;

namespace MongoDbChangeSyncer.Data;

public sealed class MongoTargetCollectionProvider(IMongoClient client) : ITargetCollectionProvider
{
    public IMongoCollection<BsonDocument> GetCollection(DatabaseName databaseName, CollectionName collectionName)
    {
        return client.GetDatabase(databaseName.Value).GetCollection<BsonDocument>(collectionName.Value);
    }
}
