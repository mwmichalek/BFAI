using System.Text.Json;
using BFAI.Contracts;
using Xunit;

namespace BFAI.Contracts.Tests;

public class CommandSerializationTests
{
    private static readonly JsonSerializerOptions Web = new(JsonSerializerDefaults.Web);

    [Fact]
    public void EmergencyStop_round_trips_as_its_own_type()
    {
        BrewCommand command = new EmergencyStop(Guid.NewGuid(), DateTimeOffset.UtcNow);

        var json = JsonSerializer.Serialize(command, Web);
        var back = JsonSerializer.Deserialize<BrewCommand>(json, Web);

        var stop = Assert.IsType<EmergencyStop>(back);
        Assert.Equal(command.CommandId, stop.CommandId);
    }

    [Fact]
    public void SetTargetTemperature_keeps_its_values()
    {
        BrewCommand command = new SetTargetTemperature(Guid.NewGuid(), DateTimeOffset.UtcNow, "mash", 66.5);

        var back = JsonSerializer.Deserialize<BrewCommand>(JsonSerializer.Serialize(command, Web), Web);

        var target = Assert.IsType<SetTargetTemperature>(back);
        Assert.Equal("mash", target.KettleId);
        Assert.Equal(66.5, target.Celsius);
    }
}
