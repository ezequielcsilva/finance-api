namespace Finance.Common.Application.Clock;

public interface IDateTimeProvider
{
    DateTime UtcNow { get; }
}
