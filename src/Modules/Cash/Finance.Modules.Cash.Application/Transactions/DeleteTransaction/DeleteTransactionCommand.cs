using Finance.Common.Application.Messaging;

namespace Finance.Modules.Cash.Application.Transactions.DeleteTransaction;

public sealed record DeleteTransactionCommand(Guid Id) : ICommand;
