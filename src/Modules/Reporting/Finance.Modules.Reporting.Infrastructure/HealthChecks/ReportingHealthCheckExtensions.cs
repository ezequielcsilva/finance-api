using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Finance.Modules.Reporting.Infrastructure.HealthChecks;

public static class ReportingHealthCheckExtensions
{
    public static IHealthChecksBuilder AddReportingHealthChecks(this IHealthChecksBuilder builder)
    {
        return builder.AddCheck<ReportingInboxHealthCheck>("reporting_inbox", tags: ["infrastructure", "messaging"]);
    }
}
