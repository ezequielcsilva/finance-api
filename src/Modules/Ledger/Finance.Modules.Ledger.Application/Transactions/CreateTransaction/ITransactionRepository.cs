using Finance.Modules.Ledger.Domain;

namespace Finance.Modules.Ledger.Application.Transactions.CreateTransaction;

public interface ITransactionRepository
{
    Task AddAsync(Transaction transaction, CancellationToken cancellationToken = default);
    Task<Transaction?> FindByIdAsync(Guid tenantId, Guid transactionId, CancellationToken cancellationToken = default);
}
