namespace Finance.Common.Infrastructure.Database;

internal sealed class EventLogEntity
{
    public Guid EventId { get; set; }
    public Guid TenantId { get; set; }
    public DateTimeOffset OccurredAtUtc { get; set; }
    public string EventType { get; set; } = string.Empty;
    public string? AggregateType { get; set; }
    public Guid? AggregateId { get; set; }
    public string? ActorUserId { get; set; }
    public string? Severity { get; set; }
    public string? CorrelationId { get; set; }
    public string Data { get; set; } = "{}";
}
