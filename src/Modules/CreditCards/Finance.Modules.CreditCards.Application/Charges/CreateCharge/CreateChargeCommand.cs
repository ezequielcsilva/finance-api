using Finance.Common.Application.Messaging;

namespace Finance.Modules.CreditCards.Application.Charges.CreateCharge;

public sealed record CreateChargeCommand(
    Guid CardId,
    decimal Amount,
    string? Description,
    DateTime OccurredAtUtc,
    Guid? CategoryId = null,
    string? Notes = null,
    Guid? InstallmentGroupId = null,
    int? InstallmentIndex = null,
    int? InstallmentCount = null) : ICommand<Guid>;
