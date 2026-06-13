using MongoDB.Bson;
using ValueOf;

namespace MongoDbChangeSyncer.Core.Models;

internal sealed class DocumentFilterFunc : ValueOf<Func<BsonDocument, BsonDocument>, DocumentFilterFunc>
{
}
