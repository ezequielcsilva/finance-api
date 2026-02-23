using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Finance.Modules.Ledgers.Infrastructure.HealthChecks;

public static class LedgerHealthCheckExtensions
{
    public static IHealthChecksBuilder AddLedgerHealthChecks(this IHealthChecksBuilder builder)
    {
        return builder
            .AddCheck<OutboxHealthCheck>("outbox", tags: ["infrastructure", "messaging"])
            .AddCheck<LedgerInboxHealthCheck>("ledger_inbox", tags: ["infrastructure", "messaging"])
            .AddCheck<ImportQueueHealthCheck>("import_queue", tags: ["infrastructure", "import"]);
    }
}
