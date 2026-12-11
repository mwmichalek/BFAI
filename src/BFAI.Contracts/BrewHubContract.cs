namespace BFAI.Contracts;

/// <summary>Route and group names shared by the API hub and its clients.</summary>
public static class BrewHubContract
{
    public const string Route = "/hubs/brew";
    public const string AgentsGroup = "agents";
    public const string DashboardsGroup = "dashboards";
}

/// <summary>Messages the hub pushes to dashboards.</summary>
public interface IDashboardClient
{
    Task ReceiveTelemetry(TelemetryFrame frame);
    Task ReceiveBatchEvent(BatchEvent batchEvent);
    Task ReceiveCommandAck(CommandAck ack);
}

/// <summary>Messages the hub pushes to the Pi agent.</summary>
public interface IAgentClient
{
    Task ReceiveCommand(BrewCommand command);
}
