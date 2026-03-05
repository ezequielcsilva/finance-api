using Finance.Common.Application.Messaging;

namespace Finance.Modules.Cash.Application.Ledgers.UpdateLedger;

public sealed record UpdateLedgerCommand(Guid LedgerId, string Name) : ICommand;
