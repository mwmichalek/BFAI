using BFAI.Contracts;

namespace BFAI.PiAgent.Hardware;

/// <summary>Switches heating elements and pumps.</summary>
public interface IDeviceController
{
    IReadOnlyList<DeviceState> GetStates();
    void Set(string deviceId, bool on);

    /// <summary>Turns everything off. Used by the emergency stop and on any fault.</summary>
    void AllOff();
}
