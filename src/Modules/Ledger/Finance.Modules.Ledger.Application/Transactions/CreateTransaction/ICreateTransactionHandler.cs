using Finance.Common.Domain;

namespace Finance.Modules.Ledger.Application.Transactions.CreateTransaction;

public interface ICreateTransactionHandler
{
    Task<Result<Guid>> Handle(CreateTransactionCommand command, CancellationToken cancellationToken);
}
