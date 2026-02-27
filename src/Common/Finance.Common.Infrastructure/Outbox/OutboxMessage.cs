namespace Finance.Common.Infrastructure.Outbox;

public sealed class OutboxMessage
{
    public Guid Id { get; init; }

    public string Type { get; init; } = string.Empty;

    public string Content { get; init; } = string.Empty;

    public DateTime OccurredOnUtc { get; init; }

    public DateTime? ProcessedOnUtc { get; init; }

    public string? Error { get; init; }

    /// <summary>
    /// W3C Trace Context: traceparent (version-traceid-spanid-flags).
    /// Persisted at SaveChanges to propagate HTTP request trace through outbox.
    /// </summary>
    public string? TraceParent { get; init; }

    /// <summary>
    /// W3C Trace Context: tracestate (vendor key-value pairs).
    /// Optional; allows continuation of distributed trace across process boundaries.
    /// </summary>
    public string? TraceState { get; init; }
}
