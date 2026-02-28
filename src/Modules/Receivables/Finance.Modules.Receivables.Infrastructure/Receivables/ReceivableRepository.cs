using Finance.Modules.Receivables.Application.Receivables;
using Finance.Modules.Receivables.Domain.Receivables;
using Finance.Modules.Receivables.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Finance.Modules.Receivables.Infrastructure.Receivables;

internal sealed class ReceivableRepository : IReceivableRepository
{
    private readonly ReceivablesDbContext _dbContext;

    public ReceivableRepository(ReceivablesDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task AddAsync(Receivable receivable, CancellationToken cancellationToken = default)
    {
        await _dbContext.Receivables.AddAsync(receivable, cancellationToken).ConfigureAwait(false);
    }

    public async Task<Receivable?> FindByIdAsync(Guid tenantId, Guid receivableId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Receivables
            .FirstOrDefaultAsync(r => r.TenantId == tenantId && r.Id == receivableId, cancellationToken).ConfigureAwait(false);
    }

    public async Task<Receivable?> FindByIdWithCustomerAsync(Guid tenantId, Guid receivableId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Receivables
            .Include(r => r.Customer)
            .FirstOrDefaultAsync(r => r.TenantId == tenantId && r.Id == receivableId, cancellationToken).ConfigureAwait(false);
    }

    public async Task<IReadOnlyList<Receivable>> GetWithCustomerAsync(
        Guid tenantId,
        Guid? ledgerId,
        ReceivableStatus? status,
        DateOnly? dueFrom,
        DateOnly? dueTo,
        CancellationToken cancellationToken = default)
    {
        IQueryable<Receivable> query = _dbContext.Receivables
            .Include(r => r.Customer)
            .Where(r => r.TenantId == tenantId);

        if (ledgerId.HasValue)
        {
            query = query.Where(r => r.LedgerId == ledgerId.Value);
        }

        if (status.HasValue)
        {
            query = query.Where(r => r.Status == status.Value);
        }

        if (dueFrom.HasValue)
        {
            query = query.Where(r => r.DueDate >= dueFrom.Value);
        }

        if (dueTo.HasValue)
        {
            query = query.Where(r => r.DueDate <= dueTo.Value);
        }

        return await query.OrderByDescending(r => r.DueDate).ToListAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task<bool> ExistsByCustomerAsync(Guid tenantId, Guid customerId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Receivables
            .AnyAsync(r => r.TenantId == tenantId && r.CustomerId == customerId, cancellationToken).ConfigureAwait(false);
    }
}
