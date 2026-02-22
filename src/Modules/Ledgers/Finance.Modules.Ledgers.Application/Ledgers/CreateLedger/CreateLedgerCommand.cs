using Finance.Common.Application.Messaging;
using Finance.Modules.Ledgers.Domain;

namespace Finance.Modules.Ledgers.Application.Ledgers.CreateLedger;

public sealed record CreateLedgerCommand(LedgerType Type, string Name) : ICommand<Guid>;
