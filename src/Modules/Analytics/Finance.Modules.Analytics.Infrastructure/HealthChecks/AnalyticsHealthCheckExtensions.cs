using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Finance.Modules.Analytics.Infrastructure.HealthChecks;

public static class AnalyticsHealthCheckExtensions
{
    public static IHealthChecksBuilder AddAnalyticsHealthChecks(this IHealthChecksBuilder builder)
    {
        return builder.AddCheck<AnalyticsInboxHealthCheck>("analytics_inbox", tags: ["infrastructure", "messaging"]);
    }
}
