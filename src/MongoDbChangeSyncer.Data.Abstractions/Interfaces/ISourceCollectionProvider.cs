using MongoDbChangeSyncer.Data.Models;

using MongoDB.Bson;
using MongoDB.Driver;

namespace MongoDbChangeSyncer.Data.Abstractions.Interfaces;

public interface ISourceCollectionProvider
{
    IMongoCollection<BsonDocument> GetCollection(IMongoDatabase database, CollectionName collectionName);
}
