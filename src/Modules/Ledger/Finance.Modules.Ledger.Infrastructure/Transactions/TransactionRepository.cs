using Finance.Modules.Ledger.Application.Transactions.CreateTransaction;
using Finance.Modules.Ledger.Domain;
using Finance.Modules.Ledger.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Finance.Modules.Ledger.Infrastructure.Transactions;

internal sealed class TransactionRepository : ITransactionRepository
{
    private readonly LedgerDbContext _dbContext;

    public TransactionRepository(LedgerDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task AddAsync(Transaction transaction, CancellationToken cancellationToken = default)
    {
        await _dbContext.Transactions.AddAsync(transaction, cancellationToken);
    }

    public async Task<Transaction?> FindByIdAsync(Guid tenantId, Guid transactionId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Transactions
            .FirstOrDefaultAsync(t => t.TenantId == tenantId && t.Id == transactionId, cancellationToken);
    }
}
