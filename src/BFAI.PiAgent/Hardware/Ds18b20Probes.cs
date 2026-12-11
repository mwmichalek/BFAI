using BFAI.Contracts;
using Iot.Device.OneWire;

namespace BFAI.PiAgent.Hardware;

/// <summary>
/// Reads DS18B20 probes through the Linux 1-Wire driver.
/// Pi setup: add "dtoverlay=w1-gpio" to /boot/firmware/config.txt and fit a 4.7k pull-up from data to 3.3V.
/// </summary>
public sealed class Ds18b20Probes : ITemperatureProbes
{
    public async Task<IReadOnlyList<ProbeReading>> ReadAllAsync(CancellationToken cancellationToken)
    {
        // TODO(perf): reading 9 probes one by one at 12-bit takes about 7 s. Trigger a simultaneous conversion
        // (w1_therm bulk read via /sys/bus/w1/devices/w1_bus_master1/therm_bulk_read) or lower the resolution.
        var readings = new List<ProbeReading>();
        foreach (var device in OneWireThermometerDevice.EnumerateDevices())
        {
            var temperature = await device.ReadTemperatureAsync();
            readings.Add(new ProbeReading(device.DeviceId, temperature.DegreesCelsius));
        }
        return readings;
    }
}
