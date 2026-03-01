namespace Finance.Modules.CreditCards.Application.Charges.CreateParceledCharge;

public sealed record CreateParceledChargeResult(
    Guid InstallmentGroupId,
    IReadOnlyList<Guid> ChargeIds);
