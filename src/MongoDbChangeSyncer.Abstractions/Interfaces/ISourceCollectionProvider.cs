using MongoDbChangeSyncer.Data.Models;

using MongoDB.Bson;
using MongoDB.Driver;

namespace MongoDbChangeSyncer.Abstractions.Interfaces;

public interface ISourceCollectionProvider
{
    IMongoCollection<BsonDocument> GetCollection(IMongoDatabase database, CollectionName collectionName);
}
