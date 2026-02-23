using Finance.Common.Application.Messaging;

namespace Finance.Modules.Ledgers.Application.PlannedTransactions.ExecutePlannedTransaction;

public sealed record ExecutePlannedTransactionCommand(Guid PlannedTransactionId) : ICommand<Guid>;
