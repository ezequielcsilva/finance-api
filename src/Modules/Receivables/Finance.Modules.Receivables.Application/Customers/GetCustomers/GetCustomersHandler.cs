using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;

namespace Finance.Modules.Receivables.Application.Customers.GetCustomers;

public sealed class GetCustomersHandler : IQueryHandler<GetCustomersQuery, IReadOnlyList<CustomerResponse>>
{
    private readonly ICustomerRepository _repository;
    private readonly ICurrentTenant _currentTenant;

    public GetCustomersHandler(ICustomerRepository repository, ICurrentTenant currentTenant)
    {
        _repository = repository;
        _currentTenant = currentTenant;
    }

    public async Task<Result<IReadOnlyList<CustomerResponse>>> Handle(GetCustomersQuery request, CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();

        IReadOnlyList<Domain.Customers.Customer> customers = await _repository.GetByTenantAsync(tenantId, cancellationToken).ConfigureAwait(false);

        var response = customers
            .Select(c => new CustomerResponse(c.Id, c.Name, c.CreatedAtUtc))
            .ToList();

        return Result.Success<IReadOnlyList<CustomerResponse>>(response);
    }
}
