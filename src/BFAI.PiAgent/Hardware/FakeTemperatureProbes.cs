using BFAI.Contracts;

namespace BFAI.PiAgent.Hardware;

/// <summary>Nine fake probes drifting around 65 °C, for running the agent on a dev machine.</summary>
public sealed class FakeTemperatureProbes : ITemperatureProbes
{
    private readonly Random random = new();

    public Task<IReadOnlyList<ProbeReading>> ReadAllAsync(CancellationToken cancellationToken)
    {
        IReadOnlyList<ProbeReading> readings = Enumerable.Range(1, 9)
            .Select(i => new ProbeReading($"fake-probe-{i}", 65 + random.NextDouble() * 2 - 1))
            .ToList();
        return Task.FromResult(readings);
    }
}
