using Finance.Common.Application.Messaging;

namespace Finance.Modules.Ledgers.Application.PlannedTransactions.SkipPlannedTransaction;

public sealed record SkipPlannedTransactionCommand(Guid PlannedTransactionId) : ICommand;
