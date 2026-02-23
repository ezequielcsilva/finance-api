using Finance.Modules.Receivables.Domain.Customers;

namespace Finance.Modules.Receivables.Application.Customers;

public interface ICustomerRepository
{
    Task AddAsync(Customer customer, CancellationToken cancellationToken = default);
    Task<Customer?> FindByIdAsync(Guid tenantId, Guid customerId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Customer>> GetByTenantAsync(Guid tenantId, CancellationToken cancellationToken = default);
    void Remove(Customer customer);
}
