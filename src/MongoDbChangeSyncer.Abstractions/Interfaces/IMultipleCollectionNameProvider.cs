namespace MongoDbChangeSyncer.Abstractions.Interfaces;

public interface IMultipleCollectionNameProvider
{
    Task<IReadOnlyCollection<string>> GetCollectionNamesAsync(string databaseName);
}
