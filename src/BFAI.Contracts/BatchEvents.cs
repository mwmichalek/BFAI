namespace BFAI.Contracts;

public sealed record BatchEvent(Guid BatchId, DateTimeOffset Timestamp, BatchEventKind Kind, string? StepName, string? Detail);

public enum BatchEventKind
{
    BatchStarted,
    StepStarted,
    StepCompleted,
    AlarmRaised,
    AlarmCleared,
    BatchCompleted
}
