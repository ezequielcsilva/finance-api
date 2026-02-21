using Finance.Common.Domain;
using Finance.Modules.Ledger.Domain;

namespace Finance.Modules.Ledger.Application.Ledgers.CreateLedger;

public sealed record CreateLedgerCommand(LedgerType Type, string Name) : ICommand<Guid>;
