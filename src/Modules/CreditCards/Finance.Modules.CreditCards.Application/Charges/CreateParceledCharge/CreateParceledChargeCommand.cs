using Finance.Common.Application.Messaging;
using Finance.Common.Domain;

namespace Finance.Modules.CreditCards.Application.Charges.CreateParceledCharge;

public sealed record CreateParceledChargeCommand(
    Guid CardId,
    decimal TotalAmount,
    int InstallmentCount,
    string? Description,
    DateTime FirstOccurredAtUtc,
    Guid? CategoryId = null,
    string? Notes = null) : ICommand<CreateParceledChargeResult>;
