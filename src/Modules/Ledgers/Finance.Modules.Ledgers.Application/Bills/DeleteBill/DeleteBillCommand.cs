using Finance.Common.Application.Messaging;

namespace Finance.Modules.Ledgers.Application.Bills.DeleteBill;

public sealed record DeleteBillCommand(Guid BillId) : ICommand;
