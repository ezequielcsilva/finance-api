using Finance.Common.Application.Messaging;
using Finance.Modules.Cash.Domain.Ledgers;

namespace Finance.Modules.Cash.Application.Ledgers.CreateLedger;

public sealed record CreateLedgerCommand(LedgerType Type, string Name, Guid? BusinessEntityId = null) : ICommand<Guid>;
