using Finance.Modules.Ledgers.Application.FinancialInsights;

namespace Finance.Modules.Ledgers.Infrastructure.FinancialInsights;

public sealed record AdviceQueueItem(
    Guid TenantId,
    FinancialInsightsTrigger Trigger,
    FinancialSnapshot Snapshot);
