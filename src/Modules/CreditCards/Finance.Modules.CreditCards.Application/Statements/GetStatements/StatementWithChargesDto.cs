namespace Finance.Modules.CreditCards.Application.Statements.GetStatements;

public sealed record StatementWithChargesDto(
    Guid Id,
    int Year,
    int Month,
    DateOnly DueDate,
    string Status,
    decimal TotalCharges,
    decimal TotalPayments,
    DateTime PeriodStartAtUtc,
    DateTime PeriodEndAtUtc,
    DateTime? ClosingAtUtc,
    IReadOnlyList<ChargeDto> Charges);

public sealed record ChargeDto(
    Guid Id,
    decimal Amount,
    string? Description,
    DateTime OccurredAtUtc,
    Guid? CategoryId,
    string? Notes,
    Guid? InstallmentGroupId,
    int? InstallmentIndex,
    int? InstallmentCount,
    DateTime? PaidAtUtc);
