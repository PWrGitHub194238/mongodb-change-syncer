using MongoDbChangeSyncer.Worker;
using MongoDbChangeSyncer.Worker.DI;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

using MongoDB.Driver;

var builder = Host.CreateApplicationBuilder(args);

var connectionString = builder.Configuration["MongoDb:ConnectionString"] ?? "mongodb://localhost:27017";
builder.Services.AddConsistencyWorker(new MongoClient(connectionString));
builder.Services.AddHostedService<Worker>();

var host = builder.Build();
await host.RunAsync();
