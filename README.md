# mongodb-change-syncer

A .NET library for defining rule-based MongoDB change stream synchronization using a fluent builder API. Define declarative rules that describe how changes in source collections should propagate to target databases and collections, with support for multi-tenant architectures.

## Overview

mongodb-change-syncer provides a fluent API for defining consistency rules that listen to MongoDB change streams and propagate changes to one or many target collections. Rules are composable, support filtering, and can target static or dynamically discovered collections. The messaging layer is abstraction-based, with MassTransit provided as a built-in implementation.

## Architecture

```
Source MongoDB Collection
        |
        v
  [Change Stream Listener]  (Background Service)
        |
        v
  [Message Bus]  (MassTransit / Azure Service Bus)
        |
        v
  [Worker Consumer]  (applies updates to targets)
        |
        v
  Target Database(s) / Collection(s)
```

## Features

- **Fluent Rule Builder** - declarative API for defining change propagation rules
- **Multi-Tenant Fan-Out** - propagate a single change to multiple target databases and collections
- **Static and Dynamic Targets** - target collections can be statically configured or discovered at runtime via providers
- **Change Filtering** - filter which change stream events trigger propagation using custom predicates
- **MassTransit Integration** - reliable message delivery with retry, dead-lettering, and concurrency control
- **Scoped Background Services** - proper DI scope management for long-running listeners
- **Keyed DI Services** - multiple independent rules coexist without interference

## Getting Started

### Define a Consistency Rule

```csharp
services.AddConsistencyToolRule("user-name-sync")
    .ForChangesFromDb("shared-db")
    .OnChange("Users", changeFilters)
    .ForTargetDatabases(tenantDatabaseIds)
    .Change(new ChangeBuilderContext
    {
        TargetCollectionName = "Orders",
        FilterDefinition = doc => new BsonDocument("userId", doc["_id"]),
        UpdateDefinition = doc => [new BsonDocument("$set", new BsonDocument("userName", doc["name"]))]
    })
    .RunInBackground();
```

### Register Messaging and Data Providers

```csharp
services.AddConsistencyMessaging(config =>
{
    // Configure MassTransit / Azure Service Bus
});

services.AddConsistencyMongoDb(config =>
{
    // Configure MongoDB connection details
});
```

## Project Structure

| Project | Purpose |
|---------|---------|
| `MongoDbChangeSyncer.Abstractions` | Public interfaces and builder contexts |
| `MongoDbChangeSyncer.Core` | Background service, models, and internal abstractions |
| `MongoDbChangeSyncer.Common` | Shared utility types (Optional, etc.) |
| `MongoDbChangeSyncer.DI` | Fluent builder API and DI registration |
| `MongoDbChangeSyncer.Data` | MongoDB data access implementations |
| `MongoDbChangeSyncer.Data.Abstractions` | Data layer interfaces |
| `MongoDbChangeSyncer.Data.DI` | Data layer DI extensions |
| `MongoDbChangeSyncer.Data.Models` | Shared data models (DatabaseName, CollectionName) |
| `MongoDbChangeSyncer.Messaging.Abstractions` | Messaging interfaces and message contracts |
| `MongoDbChangeSyncer.Messaging.MassTransit` | MassTransit implementation of messaging |
| `MongoDbChangeSyncer.Messaging.DI` | Messaging DI extensions |
| `MongoDbChangeSyncer.Worker` | Worker host project |
| `MongoDbChangeSyncer.Worker.Consumers` | Message consumers that apply changes |
| `MongoDbChangeSyncer.Worker.DI` | Worker DI extensions |
| `MongoDbChangeSyncer.Playground` | Development/testing playground |

## Tech Stack

- .NET 10
- MongoDB Driver 3.8
- MassTransit 8.5
- Microsoft.Extensions.Hosting

## License

MIT
