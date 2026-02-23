namespace Finance.Modules.Ledgers.Application.Imports;

public sealed record ImportTransactionDraft(
    DateTime OccurredAtUtc,
    decimal Amount,
    string Description,
    Guid? CategoryId = null);
