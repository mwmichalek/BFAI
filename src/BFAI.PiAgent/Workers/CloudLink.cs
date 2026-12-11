using BFAI.Contracts;
using BFAI.PiAgent.Hardware;
using Microsoft.AspNetCore.SignalR.Client;

namespace BFAI.PiAgent.Workers;

/// <summary>
/// Outbound SignalR connection to the cloud API. The Pi always dials out, so no ports are opened at home.
/// Brewing never depends on this link being up.
/// </summary>
public sealed class CloudLink(IConfiguration configuration, IDeviceController devices, ILogger<CloudLink> logger)
    : BackgroundService
{
    private HubConnection? hub;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var apiBaseUrl = configuration["Cloud:ApiBaseUrl"];
        if (string.IsNullOrWhiteSpace(apiBaseUrl))
        {
            logger.LogWarning("Cloud:ApiBaseUrl is not set; running offline");
            return;
        }

        hub = new HubConnectionBuilder()
            .WithUrl(new Uri(new Uri(apiBaseUrl), BrewHubContract.Route))
            .WithAutomaticReconnect()
            .Build();

        hub.On<BrewCommand>(nameof(IAgentClient.ReceiveCommand), HandleCommandAsync);
        hub.Reconnected += _ => hub.InvokeAsync("JoinAsAgent");

        while (!stoppingToken.IsCancellationRequested && hub.State == HubConnectionState.Disconnected)
        {
            try
            {
                await hub.StartAsync(stoppingToken);
                await hub.InvokeAsync("JoinAsAgent", stoppingToken);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogWarning(ex, "Cloud connection failed; retrying in 10 s");
                await Task.Delay(TimeSpan.FromSeconds(10), stoppingToken);
            }
        }
    }

    public async Task TryPublishAsync(TelemetryFrame frame, CancellationToken cancellationToken)
    {
        if (hub?.State == HubConnectionState.Connected)
        {
            await hub.SendAsync("PublishTelemetry", frame, cancellationToken);
        }
    }

    private async Task HandleCommandAsync(BrewCommand command)
    {
        var accepted = true;
        string? reason = null;
        switch (command)
        {
            case EmergencyStop:
                devices.AllOff();
                break;
            case SetDevice set:
                devices.Set(set.DeviceId, set.On);
                break;
            default:
                // TODO(brew-engine): route step and temperature commands to the brew step engine.
                accepted = false;
                reason = "Not implemented yet";
                break;
        }

        if (hub is not null)
        {
            await hub.SendAsync("PublishCommandAck", new CommandAck(command.CommandId, accepted, reason, DateTimeOffset.UtcNow));
        }
    }

    public override async Task StopAsync(CancellationToken cancellationToken)
    {
        await base.StopAsync(cancellationToken);
        if (hub is not null)
        {
            await hub.DisposeAsync();
        }
    }
}
