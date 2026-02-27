using Finance.Common.Application.Messaging;

namespace Finance.Modules.Ledgers.Application.FinancialInsights.GetFinancialSummary;

public sealed record GetFinancialSummaryQuery : IQuery<FinancialSummaryResponse?>;
