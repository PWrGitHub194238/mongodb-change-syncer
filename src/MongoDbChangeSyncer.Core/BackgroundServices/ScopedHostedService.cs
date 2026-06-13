using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace MongoDbChangeSyncer.Core.BackgroundServices;

internal sealed class ScopedHostedService<TService>(
    IServiceScopeFactory scopeFactory,
    Func<IServiceProvider, TService> serviceFactory,
    ILogger<ScopedHostedService<ChangeStreamBackgroundService>> logger) : IHostedService
    where TService : IHostedService
{
    private IServiceScope? scope;
    private TService? inner;

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        logger.LogInformation("Starting scoped hosted service for {ServiceType}", typeof(TService).FullName);

        // Create scope and service inside try/catch to ensure proper cleanup on failure.
        // Without this, if serviceFactory or StartAsync throws, the created scope would
        // leak (never disposed), causing resource leaks for any scoped services.
        IServiceScope? createdScope = null;
        try
        {
            createdScope = scopeFactory.CreateScope();
            this.inner = serviceFactory(createdScope.ServiceProvider);
            await this.inner.StartAsync(cancellationToken);

            // Only assign to field after successful start
            this.scope = createdScope;
        }
        catch
        {
            // Dispose the scope if we fail to start, preventing resource leaks
            createdScope?.Dispose();
            throw;
        }
    }

    public async Task StopAsync(CancellationToken cancellationToken)
    {
        logger.LogInformation("Stopping scoped hosted service for {ServiceType}", typeof(TService).FullName);
        if (this.inner is not null)
        {
            await this.inner.StopAsync(cancellationToken);
        }

        this.scope?.Dispose();
    }
}
