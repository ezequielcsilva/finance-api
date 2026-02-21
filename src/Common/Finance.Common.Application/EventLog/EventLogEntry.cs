namespace Finance.Common.Application.EventLog;

public sealed class EventLogEntry
{
    public Guid EventId { get; init; } = Guid.NewGuid();
    public required Guid TenantId { get; init; }
    public required DateTimeOffset OccurredAtUtc { get; init; }
    public required string EventType { get; init; }
    public string? AggregateType { get; init; }
    public Guid? AggregateId { get; init; }
    public string? ActorUserId { get; init; }
    public string? Severity { get; init; }
    public string? CorrelationId { get; init; }
    public required object Data { get; init; }
}
