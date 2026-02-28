using System.Data.Common;
using Dapper;
using Finance.Common.Application.Clock;
using Finance.Common.Application.Data;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Finance.Modules.Analytics.Infrastructure.HealthChecks;

internal sealed class AnalyticsInboxHealthCheck(
    IDbConnectionFactory dbConnectionFactory,
    IDateTimeProvider dateTimeProvider) : IHealthCheck
{
    private const string Schema = "analytics";
    private const int DegradedThreshold = 50;
    private const int UnhealthyThreshold = 200;
    private static readonly TimeSpan DegradedAge = TimeSpan.FromMinutes(30);
    private static readonly TimeSpan UnhealthyAge = TimeSpan.FromHours(2);

    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        try
        {
            DbConnection connection = await dbConnectionFactory.OpenConnectionAsync().ConfigureAwait(false);
            try
            {
                string countSql = $"""
                SELECT COUNT(*) FROM {Schema}.inbox_messages
                WHERE processed_on_utc IS NULL
                """;
                int count = await connection.ExecuteScalarAsync<int>(new CommandDefinition(countSql, cancellationToken: cancellationToken)).ConfigureAwait(false);

                string oldestSql = $"""
                SELECT MIN(occurred_on_utc) FROM {Schema}.inbox_messages
                WHERE processed_on_utc IS NULL
                """;
                DateTime? oldestUtc = await connection.ExecuteScalarAsync<DateTime?>(new CommandDefinition(oldestSql, cancellationToken: cancellationToken)).ConfigureAwait(false);

                DateTime now = dateTimeProvider.UtcNow;
                TimeSpan? age = oldestUtc.HasValue ? now - oldestUtc.Value : null;

                string description = $"Analytics inbox: {count} pending";
                if (age.HasValue)
                {
                    description += $", oldest {age.Value.TotalMinutes:F0} min ago";
                }

                if (count >= UnhealthyThreshold || age.HasValue && age.Value >= UnhealthyAge)
                {
                    return HealthCheckResult.Unhealthy(description, data: CreateData(count, age));
                }

                if (count >= DegradedThreshold || age.HasValue && age.Value >= DegradedAge)
                {
                    return HealthCheckResult.Degraded(description, data: CreateData(count, age));
                }

                return HealthCheckResult.Healthy(description, data: CreateData(count, age));
            }
            finally
            {
                await connection.DisposeAsync().ConfigureAwait(false);
            }
        }
        catch (Exception ex)
        {
            return HealthCheckResult.Unhealthy("Analytics inbox health check failed", ex);
        }
    }

    private static Dictionary<string, object> CreateData(int count, TimeSpan? age)
    {
        var data = new Dictionary<string, object> { ["pending_count"] = count };
        if (age.HasValue)
        {
            data["oldest_minutes"] = age.Value.TotalMinutes;
        }
        return data;
    }
}
