using BFAI.Contracts;

namespace BFAI.PiAgent.Services;

/// <summary>Latest telemetry, shared by the kiosk UI and the cloud link.</summary>
public sealed class LiveState
{
    public TelemetryFrame? Latest { get; private set; }

    public event Action? Changed;

    public void Update(TelemetryFrame frame)
    {
        Latest = frame;
        Changed?.Invoke();
    }
}
