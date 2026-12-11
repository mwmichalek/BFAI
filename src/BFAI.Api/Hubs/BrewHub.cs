using BFAI.Contracts;
using Microsoft.AspNetCore.SignalR;

namespace BFAI.Api.Hubs;

/// <summary>
/// Relays live data between the Pi agent and dashboards.
/// The Pi calls PublishTelemetry; dashboards call SendCommand.
/// </summary>
public sealed class BrewHub(ILogger<BrewHub> logger) : Hub
{
    // TODO(auth): replace with role checks once Google sign-in and the device key are in place.
    public Task JoinAsAgent() => Groups.AddToGroupAsync(Context.ConnectionId, BrewHubContract.AgentsGroup);

    public Task JoinAsDashboard() => Groups.AddToGroupAsync(Context.ConnectionId, BrewHubContract.DashboardsGroup);

    public async Task PublishTelemetry(TelemetryFrame frame)
    {
        // TODO(storage): queue for batched insert into TemperatureReadings.
        await Clients.Group(BrewHubContract.DashboardsGroup).SendAsync(nameof(IDashboardClient.ReceiveTelemetry), frame);
    }

    public Task PublishBatchEvent(BatchEvent batchEvent) =>
        Clients.Group(BrewHubContract.DashboardsGroup).SendAsync(nameof(IDashboardClient.ReceiveBatchEvent), batchEvent);

    public Task PublishCommandAck(CommandAck ack) =>
        Clients.Group(BrewHubContract.DashboardsGroup).SendAsync(nameof(IDashboardClient.ReceiveCommandAck), ack);

    public Task SendCommand(BrewCommand command)
    {
        logger.LogInformation("Relaying {CommandType} {CommandId} to agent", command.GetType().Name, command.CommandId);
        return Clients.Group(BrewHubContract.AgentsGroup).SendAsync(nameof(IAgentClient.ReceiveCommand), command);
    }
}
