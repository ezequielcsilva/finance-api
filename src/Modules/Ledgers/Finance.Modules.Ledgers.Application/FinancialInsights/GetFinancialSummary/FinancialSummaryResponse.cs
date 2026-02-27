using Finance.Common.Application.Shared;

namespace Finance.Modules.Ledgers.Application.FinancialInsights.GetFinancialSummary;

/// <summary>
/// Resumo financeiro para dashboard. Saldo = acumulado até hoje; MonthlyIncome = entradas do mês corrente.
/// </summary>
public sealed record FinancialSummaryResponse(
    decimal TotalBalance,
    decimal MonthlyIncome,
    decimal TotalBalanceProjected,
    decimal PlannedIncomes30d,
    decimal Obligations30d,
    decimal ProjectedFreeCash30d,
    decimal MonthlyCommitment,
    IReadOnlyList<LedgerBalanceDto> LedgerBalances);
