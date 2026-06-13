using MongoDbChangeSyncer.Data.Models;

using MongoDB.Driver;

namespace MongoDbChangeSyncer.Abstractions.Interfaces;

public interface ISourceDatabaseProvider
{
    IMongoDatabase GetDatabase(DatabaseName databaseName);
}
