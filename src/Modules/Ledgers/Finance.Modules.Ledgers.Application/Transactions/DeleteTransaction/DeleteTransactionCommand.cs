using Finance.Common.Application.Messaging;

namespace Finance.Modules.Ledgers.Application.Transactions.DeleteTransaction;

public sealed record DeleteTransactionCommand(Guid TransactionId) : ICommand;
