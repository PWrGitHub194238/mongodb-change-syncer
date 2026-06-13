using MongoDbChangeSyncer.Data.Models;

using MongoDB.Driver;

namespace MongoDbChangeSyncer.Data.Abstractions.Interfaces;

public interface ISourceDatabaseProvider
{
    IMongoDatabase GetDatabase(DatabaseName databaseName);
}
