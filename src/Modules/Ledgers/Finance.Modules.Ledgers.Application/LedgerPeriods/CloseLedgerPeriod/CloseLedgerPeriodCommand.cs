using Finance.Common.Application.Messaging;

namespace Finance.Modules.Ledgers.Application.LedgerPeriods.CloseLedgerPeriod;

public sealed record CloseLedgerPeriodCommand(Guid LedgerId, int Year, int Month) : ICommand;
