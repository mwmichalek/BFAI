using BFAI.Contracts;
using BFAI.PiAgent.Hardware;
using BFAI.PiAgent.Services;

namespace BFAI.PiAgent.Workers;

/// <summary>Samples every probe and device once a second and publishes the frame locally and to the cloud.</summary>
public sealed class TelemetryWorker(
    ITemperatureProbes probes,
    IDeviceController devices,
    LiveState liveState,
    CloudLink cloud,
    ILogger<TelemetryWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(1));
        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            try
            {
                var readings = await probes.ReadAllAsync(stoppingToken);
                var frame = new TelemetryFrame(null, DateTimeOffset.UtcNow, readings, devices.GetStates());
                liveState.Update(frame);
                await cloud.TryPublishAsync(frame, stoppingToken);
                // TODO(storage): append to local SQLite so nothing is lost while offline.
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                // TODO(safety): a lost probe must turn off that kettle's element.
                logger.LogError(ex, "Telemetry sample failed");
            }
        }
    }
}
