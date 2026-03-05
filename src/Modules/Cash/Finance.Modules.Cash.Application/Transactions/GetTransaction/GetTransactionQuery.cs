using Finance.Common.Application.Messaging;

namespace Finance.Modules.Cash.Application.Transactions.GetTransaction;

public sealed record GetTransactionQuery(Guid TransactionId) : IQuery<TransactionDetailDto?>;
