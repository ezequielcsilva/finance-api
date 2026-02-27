namespace Finance.Modules.Ledgers.Application.PlannedTransactions.GetPlannedTransactions;

/// <summary>
/// Resposta de transação planejada com dados da transação efetivada quando Status = Posted.
/// LinkedTransactionId, LinkedAmount e LinkedOccurredAt permitem comparar planejado x efetivado.
/// Description é calculado em tempo de execução a partir da origem (InstallmentPlan, Bill, Goal, etc).
/// </summary>
public sealed record PlannedTransactionResponse(
    Guid Id,
    Guid LedgerId,
    decimal Amount,
    DateOnly PlannedDate,
    string SourceType,
    Guid? SourceId,
    string Status,
    string? Description,
    Guid? LinkedTransactionId,
    decimal? LinkedAmount,
    DateOnly? LinkedOccurredAt,
    decimal? AmountVariance,
    int? DateVarianceDays);
