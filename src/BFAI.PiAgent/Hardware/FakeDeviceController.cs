using System.Collections.Concurrent;
using BFAI.Contracts;

namespace BFAI.PiAgent.Hardware;

public sealed class FakeDeviceController : IDeviceController
{
    private readonly ConcurrentDictionary<string, DeviceState> states = new(new Dictionary<string, DeviceState>
    {
        ["hlt-element"] = new("hlt-element", DeviceKind.HeatingElement, false),
        ["mash-element"] = new("mash-element", DeviceKind.HeatingElement, false),
        ["boil-element"] = new("boil-element", DeviceKind.HeatingElement, false),
        ["circulation-pump"] = new("circulation-pump", DeviceKind.Pump, false),
        ["transfer-pump"] = new("transfer-pump", DeviceKind.Pump, false),
    });

    public IReadOnlyList<DeviceState> GetStates() => states.Values.OrderBy(s => s.DeviceId).ToList();

    public void Set(string deviceId, bool on) =>
        states.AddOrUpdate(deviceId, id => new DeviceState(id, DeviceKind.Switch, on), (_, s) => s with { IsOn = on });

    public void AllOff()
    {
        foreach (var id in states.Keys)
        {
            Set(id, false);
        }
    }
}
