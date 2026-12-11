using BFAI.Contracts;

namespace BFAI.PiAgent.Hardware;

public interface ITemperatureProbes
{
    /// <summary>Reads every probe on the bus. Must finish well inside the 1 second telemetry interval.</summary>
    Task<IReadOnlyList<ProbeReading>> ReadAllAsync(CancellationToken cancellationToken);
}
