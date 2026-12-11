using System.Text.Json.Serialization;

namespace BFAI.Contracts;

/// <summary>A command sent from a dashboard to the Pi agent. The Pi always answers with a <see cref="CommandAck"/>.</summary>
[JsonPolymorphic(TypeDiscriminatorPropertyName = "$type")]
[JsonDerivedType(typeof(SetTargetTemperature), "setTarget")]
[JsonDerivedType(typeof(SetDevice), "setDevice")]
[JsonDerivedType(typeof(AdvanceStep), "advanceStep")]
[JsonDerivedType(typeof(PauseBrew), "pause")]
[JsonDerivedType(typeof(EmergencyStop), "emergencyStop")]
public abstract record BrewCommand(Guid CommandId, DateTimeOffset IssuedAt);

public sealed record SetTargetTemperature(Guid CommandId, DateTimeOffset IssuedAt, string KettleId, double Celsius)
    : BrewCommand(CommandId, IssuedAt);

public sealed record SetDevice(Guid CommandId, DateTimeOffset IssuedAt, string DeviceId, bool On)
    : BrewCommand(CommandId, IssuedAt);

public sealed record AdvanceStep(Guid CommandId, DateTimeOffset IssuedAt)
    : BrewCommand(CommandId, IssuedAt);

public sealed record PauseBrew(Guid CommandId, DateTimeOffset IssuedAt)
    : BrewCommand(CommandId, IssuedAt);

/// <summary>Turns off every heater and pump. The Pi must honour this even if it rejects everything else.</summary>
public sealed record EmergencyStop(Guid CommandId, DateTimeOffset IssuedAt)
    : BrewCommand(CommandId, IssuedAt);

public sealed record CommandAck(Guid CommandId, bool Accepted, string? Reason, DateTimeOffset AckedAt);
