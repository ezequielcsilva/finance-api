using Finance.Modules.Receivables.Application.Customers;
using Finance.Modules.Receivables.Domain.Customers;
using Finance.Modules.Receivables.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Finance.Modules.Receivables.Infrastructure.Customers;

internal sealed class CustomerRepository : ICustomerRepository
{
    private readonly ReceivablesDbContext _dbContext;

    public CustomerRepository(ReceivablesDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task AddAsync(Customer customer, CancellationToken cancellationToken = default)
    {
        await _dbContext.Customers.AddAsync(customer, cancellationToken).ConfigureAwait(false);
    }

    public async Task<Customer?> FindByIdAsync(Guid tenantId, Guid customerId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Customers
            .FirstOrDefaultAsync(c => c.TenantId == tenantId && c.Id == customerId, cancellationToken).ConfigureAwait(false);
    }

    public async Task<IReadOnlyList<Customer>> GetByTenantAsync(Guid tenantId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Customers
            .Where(c => c.TenantId == tenantId)
            .OrderBy(c => c.Name)
            .ToListAsync(cancellationToken).ConfigureAwait(false);
    }

    public void Remove(Customer customer)
    {
        _dbContext.Customers.Remove(customer);
    }
}
