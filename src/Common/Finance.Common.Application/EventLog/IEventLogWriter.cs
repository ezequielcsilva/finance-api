namespace Finance.Common.Application.EventLog;

public interface IEventLogWriter
{
    Task AppendAsync(EventLogEntry entry, CancellationToken ct = default);
}
