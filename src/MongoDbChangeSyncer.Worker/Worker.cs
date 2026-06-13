using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace MongoDbChangeSyncer.Worker;

public sealed class Worker(ILogger<Worker> logger) : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        while (!cancellationToken.IsCancellationRequested)
        {
            if (logger.IsEnabled(LogLevel.Information))
            {
                logger.LogInformation("Worker running at: {Time}", DateTimeOffset.Now);
            }

            await Task.Delay(10000, cancellationToken);
        }
    }

    public async Task StopAsync(CancellationToken cancellationToken)
    {
        if (logger.IsEnabled(LogLevel.Information))
        {
            logger.LogInformation("Worker running at: {Time}", DateTimeOffset.Now);
        }

        await Task.Delay(1000, cancellationToken);
    }
}
