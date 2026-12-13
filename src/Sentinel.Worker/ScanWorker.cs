namespace Sentinel.Worker;

/// <summary>
/// Scheduled marketplace scanning. The foundation scaffold only proves the
/// host runs; search execution lands with the Worker slice.
/// </summary>
public sealed class ScanWorker(ILogger<ScanWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        logger.LogInformation("Sentinel Worker started; no searches configured yet.");
        await Task.Delay(Timeout.Infinite, stoppingToken);
    }
}
