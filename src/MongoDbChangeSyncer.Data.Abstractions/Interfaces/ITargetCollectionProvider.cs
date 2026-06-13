using MongoDbChangeSyncer.Data.Models;

using MongoDB.Bson;
using MongoDB.Driver;

namespace MongoDbChangeSyncer.Data.Abstractions.Interfaces;

public interface ITargetCollectionProvider
{
    IMongoCollection<BsonDocument> GetCollection(DatabaseName databaseName, CollectionName collectionName);
}
