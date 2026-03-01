using System.Data.Common;
using Dapper;
using Finance.Common.Application.Clock;
using Finance.Common.Application.Data;
using Finance.Modules.Reporting.Infrastructure.Database;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Finance.Modules.Reporting.Infrastructure.HealthChecks;

internal sealed class ReportingInboxHealthCheck(
    IDbConnectionFactory dbConnectionFactory,
    IDateTimeProvider dateTimeProvider) : IHealthCheck
{
    private const string Schema = Schemas.Reporting;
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
            DbConnection connection = await dbConnectionFactory.OpenConnectionAsync();
            try
            {
                string countSql = $"""
                SELECT COUNT(*) FROM {Schema}.inbox_messages
                WHERE processed_on_utc IS NULL
                """;
                int count = await connection.ExecuteScalarAsync<int>(new CommandDefinition(countSql, cancellationToken: cancellationToken));

                string oldestSql = $"""
                SELECT MIN(occurred_on_utc) FROM {Schema}.inbox_messages
                WHERE processed_on_utc IS NULL
                """;
                DateTime? oldestUtc = await connection.ExecuteScalarAsync<DateTime?>(new CommandDefinition(oldestSql, cancellationToken: cancellationToken));

                DateTime now = dateTimeProvider.UtcNow;
                TimeSpan? age = oldestUtc.HasValue ? now - oldestUtc.Value : null;

                string description = $"Reporting inbox: {count} pending";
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
                await connection.DisposeAsync();
            }
        }
        catch (Exception ex)
        {
            return HealthCheckResult.Unhealthy("Reporting inbox health check failed", ex);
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
