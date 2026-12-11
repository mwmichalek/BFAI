using System.Device.Gpio;
using System.Device.Gpio.Drivers;
using BFAI.Contracts;

namespace BFAI.PiAgent.Hardware;

/// <summary>
/// Drives relays/SSRs from Pi 5 GPIO. The Pi 5 routes GPIO through the RP1 chip, so use the libgpiod driver.
/// TODO(hardware): map device ids to pins from configuration once the hardware design is shared.
/// </summary>
public sealed class GpioDeviceController : IDeviceController, IDisposable
{
    private readonly GpioController gpio = new(new LibGpiodDriver());
    private readonly Dictionary<string, (int Pin, DeviceKind Kind)> pins = new();

    public IReadOnlyList<DeviceState> GetStates() =>
        pins.Select(p => new DeviceState(p.Key, p.Value.Kind, gpio.Read(p.Value.Pin) == PinValue.High)).ToList();

    public void Set(string deviceId, bool on)
    {
        if (pins.TryGetValue(deviceId, out var entry))
        {
            gpio.Write(entry.Pin, on ? PinValue.High : PinValue.Low);
        }
    }

    public void AllOff()
    {
        foreach (var entry in pins.Values)
        {
            gpio.Write(entry.Pin, PinValue.Low);
        }
    }

    public void Dispose() => gpio.Dispose();
}
