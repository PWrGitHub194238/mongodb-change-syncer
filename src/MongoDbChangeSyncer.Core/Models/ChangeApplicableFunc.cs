using MongoDB.Bson;
using MongoDB.Driver;
using ValueOf;

namespace MongoDbChangeSyncer.Core.Models;

internal class ChangeApplicableFunc : ValueOf<Func<ChangeStreamDocument<BsonDocument>, bool>, ChangeApplicableFunc>
{
}
