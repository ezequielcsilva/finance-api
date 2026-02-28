using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Receivables.Application.Abstractions.Data;
using Finance.Modules.Receivables.Domain.Customers;

namespace Finance.Modules.Receivables.Application.Customers.AnonymizeCustomer;

public sealed class AnonymizeCustomerHandler : ICommandHandler<AnonymizeCustomerCommand>
{
    private readonly ICustomerRepository _customerRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentTenant _currentTenant;

    public AnonymizeCustomerHandler(
        ICustomerRepository customerRepository,
        IUnitOfWork unitOfWork,
        ICurrentTenant currentTenant)
    {
        _customerRepository = customerRepository;
        _unitOfWork = unitOfWork;
        _currentTenant = currentTenant;
    }

    public async Task<Result> Handle(AnonymizeCustomerCommand request, CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();

        Customer? customer = await _customerRepository.FindByIdAsync(tenantId, request.CustomerId, cancellationToken).ConfigureAwait(false);
        if (customer is null)
        {
            return Result.Failure(Error.NotFound("Customer.NotFound", "Customer not found"));
        }

        customer.Anonymize();
        await _unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Result.Success();
    }
}
