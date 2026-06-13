using MongoDbChangeSyncer.Data.Abstractions.Interfaces;
using MongoDbChangeSyncer.Data.Models;

using MongoDB.Bson;
using MongoDB.Driver;

namespace MongoDbChangeSyncer.Data;

public sealed class MongoSourceCollectionProvider : ISourceCollectionProvider
{
    public IMongoCollection<BsonDocument> GetCollection(IMongoDatabase database, CollectionName collectionName)
    {
        return database.GetCollection<BsonDocument>(collectionName.Value);
    }
}
