using MongoDbChangeSyncer.Abstractions.Builders.Changes;
using MongoDbChangeSyncer.DI.Builders;
using MongoDbChangeSyncer.Messaging.MassTransit;
using MongoDbChangeSyncer.Data.DI;

using Microsoft.Extensions.DependencyInjection;

using MongoDB.Bson;
using MongoDB.Driver;

var services = new ServiceCollection();

services.AddConsistencyMongodb(new MongoClient("mongodb://localhost:27017"));
services.AddConsistencyMassTransitInMemoryMessaging();

services
    .AddConsistencyToolRule("rule#1")
    .ForChangesFromDb("system_db")
    .OnChange(
        "usr.test",
        new BsonDocument
        {
            {
                "$match", new BsonDocument
                {
                    {
                        "updateDescription.updatedFields.version1", // field version is updated
                        new BsonDocument
                        {
                            { "$exists", true }
                        }
                    }
                }
            }
        })
    .ForTargetDatabases("69247b8ee87f758cc82c80d3", "69247b8ee87f758cc82c80d4")
    .Change(new ChangeBuilderContext
    {
        TargetCollectionName = "audit_target",
        FilterDefinition = doc => new BsonDocument("AuditInfo.UpdatedBy.UserId", new BsonDocument("$exists", true)),
        UpdateDefinition = doc => [new BsonDocument("$set", new BsonDocument("LastProcessed", DateTime.UtcNow))]
    })
    .RunInBackground();

var serviceProvider = services.BuildServiceProvider();
Console.WriteLine("Change syncer playground configured. Press any key to exit.");
Console.ReadKey();
