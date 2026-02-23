using Finance.Common.Application.Messaging;

namespace Finance.Modules.Ledgers.Application.LedgerPeriods.ReopenLedgerPeriod;

public sealed record ReopenLedgerPeriodCommand(Guid LedgerId, int Year, int Month) : ICommand;
