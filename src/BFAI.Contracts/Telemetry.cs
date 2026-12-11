namespace BFAI.Contracts;

/// <summary>One snapshot of every probe and device, sent by the Pi about once a second.</summary>
public sealed record TelemetryFrame(
    Guid? BatchId,
    DateTimeOffset Timestamp,
    IReadOnlyList<ProbeReading> Probes,
    IReadOnlyList<DeviceState> Devices);

/// <summary>A DS18B20 reading. ProbeId is the sensor's 1-Wire id, e.g. "28-0000075a1b2c".</summary>
public sealed record ProbeReading(string ProbeId, double Celsius);

public sealed record DeviceState(string DeviceId, DeviceKind Kind, bool IsOn, double? DutyPercent = null);

public enum DeviceKind
{
    HeatingElement,
    Pump,
    Valve,
    Switch
}
