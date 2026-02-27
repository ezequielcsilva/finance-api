using Finance.Common.Application.Shared;

namespace Finance.Modules.Ledgers.Application.FinancialInsights;

/// <summary>
/// Snapshot financeiro com saldo atual (realizado) e projeção.
/// TotalBalance = saldo acumulado até hoje (somente efetivado).
/// MonthlyIncome = renda mensal = todas as entradas do mês corrente de todas as contas (exclui transferências).
/// TotalBalanceProjected = saldo projetado considerando planejados nos próximos 30 dias.
/// ProjectedFreeCash30d = caixa livre projetada (já desconsidera cartões).
/// </summary>
public sealed record FinancialSnapshot(
    Guid TenantId,
    decimal TotalBalance,
    decimal MonthlyIncome,
    decimal TotalBalanceProjected,
    decimal PlannedIncomes30d,
    decimal Obligations30d,
    decimal Obligations60d,
    decimal Obligations90d,
    decimal ProjectedFreeCash30d,
    decimal MonthlyCommitment,
    decimal PreviousMonthlyCommitment,
    IReadOnlyList<LedgerBalanceDto> LedgerBalances,
    IReadOnlyList<PlannedObligationDto> PlannedObligations30d,
    IReadOnlyList<BillDueDto> Bills,
    IReadOnlyList<CardInfoDto> CreditCards,
    IReadOnlyList<GoalDto> Goals);

public sealed record PlannedObligationDto(Guid LedgerId, DateOnly PlannedDate, decimal Amount, string SourceType, Guid? SourceId);

public sealed record BillDueDto(Guid BillId, Guid LedgerId, string Name, decimal Amount, int DueDay, bool IsEssential);

public sealed record CardInfoDto(
    Guid AccountId,
    string Name,
    decimal? CreditLimit,
    decimal CurrentBalance,
    int? ClosingDay,
    int? DueDay);

public sealed record GoalDto(Guid GoalId, Guid LedgerId, string Name, decimal MonthlyContribution, decimal? TargetAmount, DateOnly? TargetDate, bool IsActive);
