using MongoDbChangeSyncer.Data.Models;

namespace MongoDbChangeSyncer.Data.Abstractions.Interfaces;

public interface IMultipleCollectionNameProvider
{
    Task<IReadOnlyCollection<CollectionName>> GetCollectionNamesAsync(DatabaseName databaseName);
}
