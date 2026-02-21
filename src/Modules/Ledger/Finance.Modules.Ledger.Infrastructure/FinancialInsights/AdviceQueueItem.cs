using Finance.Modules.Ledger.Application.FinancialInsights;

namespace Finance.Modules.Ledger.Infrastructure.FinancialInsights;

public sealed record AdviceQueueItem(
    Guid TenantId,
    FinancialInsightsTrigger Trigger,
    FinancialSnapshot Snapshot);
