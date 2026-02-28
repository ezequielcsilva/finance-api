using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Receivables.Application.Abstractions.Data;
using Finance.Modules.Receivables.Application.Receivables;

namespace Finance.Modules.Receivables.Application.Customers.DeleteCustomer;

public sealed class DeleteCustomerHandler : ICommandHandler<DeleteCustomerCommand>
{
    private readonly ICustomerRepository _customerRepository;
    private readonly IReceivableRepository _receivableRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentTenant _currentTenant;

    public DeleteCustomerHandler(
        ICustomerRepository customerRepository,
        IReceivableRepository receivableRepository,
        IUnitOfWork unitOfWork,
        ICurrentTenant currentTenant)
    {
        _customerRepository = customerRepository;
        _receivableRepository = receivableRepository;
        _unitOfWork = unitOfWork;
        _currentTenant = currentTenant;
    }

    public async Task<Result> Handle(DeleteCustomerCommand request, CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();

        Finance.Modules.Receivables.Domain.Customers.Customer? customer = await _customerRepository.FindByIdAsync(tenantId, request.CustomerId, cancellationToken).ConfigureAwait(false);
        if (customer is null)
        {
            return Result.Failure(Error.NotFound("Customer.NotFound", "Customer not found"));
        }

        bool hasReceivables = await _receivableRepository.ExistsByCustomerAsync(tenantId, request.CustomerId, cancellationToken).ConfigureAwait(false);
        if (hasReceivables)
        {
            return Result.Failure(Error.Conflict("Customer.HasReceivables", "Cannot delete customer with existing receivables"));
        }

        _customerRepository.Remove(customer);
        await _unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Result.Success();
    }
}
