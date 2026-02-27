using Finance.Common.Application.Messaging;

namespace Finance.Modules.Ledgers.Application.Bills.PayBill;

public sealed record PayBillCommand(
    Guid BillId,
    decimal Amount,
    Guid AccountId,
    Guid? CategoryId = null,
    DateTime? OccurredAtUtc = null) : ICommand<Guid>;
