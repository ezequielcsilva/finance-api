using Finance.Modules.Receivables.Application.Receivables;
using Finance.Modules.Receivables.Domain.Receivables;
using Finance.Modules.Receivables.Infrastructure.Database;

namespace Finance.Modules.Receivables.Infrastructure.Receivables;

internal sealed class ReceivablePaymentRepository : IReceivablePaymentRepository
{
    private readonly ReceivablesDbContext _dbContext;

    public ReceivablePaymentRepository(ReceivablesDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task AddAsync(ReceivablePayment payment, CancellationToken cancellationToken = default)
    {
        await _dbContext.ReceivablePayments.AddAsync(payment, cancellationToken).ConfigureAwait(false);
    }
}
