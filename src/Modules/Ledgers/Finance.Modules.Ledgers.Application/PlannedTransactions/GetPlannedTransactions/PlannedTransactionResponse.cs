namespace Finance.Modules.Ledgers.Application.PlannedTransactions.GetPlannedTransactions;

public sealed record PlannedTransactionResponse(
    Guid Id,
    Guid LedgerId,
    decimal Amount,
    DateOnly PlannedDate,
    string SourceType,
    Guid? SourceId,
    string Status,
    Guid? LinkedTransactionId);
