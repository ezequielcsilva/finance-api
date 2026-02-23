using Finance.Modules.Ledgers.Application.Imports;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Finance.Modules.Ledgers.Infrastructure.HealthChecks;

internal sealed class ImportQueueHealthCheck(IBackgroundImportQueue importQueue) : IHealthCheck
{
    private const int DegradedThreshold = 20;
    private const int UnhealthyThreshold = 80;

    public Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        int count = importQueue.Count;

        string description = $"Import queue: {count} items";
        var data = new Dictionary<string, object> { ["backlog_count"] = count };

        if (count >= UnhealthyThreshold)
        {
            return Task.FromResult(HealthCheckResult.Unhealthy(description, data: data));
        }

        if (count >= DegradedThreshold)
        {
            return Task.FromResult(HealthCheckResult.Degraded(description, data: data));
        }

        return Task.FromResult(HealthCheckResult.Healthy(description, data: data));
    }
}
