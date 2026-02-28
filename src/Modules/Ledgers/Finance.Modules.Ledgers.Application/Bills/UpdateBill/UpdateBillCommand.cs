using Finance.Common.Application.Messaging;
using Finance.Modules.Ledgers.Domain.Bills;

namespace Finance.Modules.Ledgers.Application.Bills.UpdateBill;

public sealed record UpdateBillCommand(
    Guid BillId,
    string? Name = null,
    decimal? Amount = null,
    int? DueDay = null,
    BillFrequency? Frequency = null,
    string? Category = null,
    bool? IsEssential = null,
    Guid? PaymentAccountId = null) : ICommand;
