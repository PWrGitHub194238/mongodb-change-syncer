using MongoDB.Bson;
using ValueOf;

namespace MongoDbChangeSyncer.Core.Models;

internal sealed class DocumentUpdateFunc : ValueOf<Func<BsonDocument, BsonDocument[]>, DocumentUpdateFunc>
{
}
