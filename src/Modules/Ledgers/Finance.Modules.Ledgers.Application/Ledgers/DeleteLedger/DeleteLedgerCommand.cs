using Finance.Common.Application.Messaging;

namespace Finance.Modules.Ledgers.Application.Ledgers.DeleteLedger;

public sealed record DeleteLedgerCommand(Guid LedgerId) : ICommand;
