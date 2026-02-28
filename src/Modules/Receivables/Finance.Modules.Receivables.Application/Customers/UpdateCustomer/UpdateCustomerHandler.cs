using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Receivables.Application.Abstractions.Data;

namespace Finance.Modules.Receivables.Application.Customers.UpdateCustomer;

public sealed class UpdateCustomerHandler : ICommandHandler<UpdateCustomerCommand>
{
    private readonly ICustomerRepository _repository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentTenant _currentTenant;

    public UpdateCustomerHandler(ICustomerRepository repository, IUnitOfWork unitOfWork, ICurrentTenant currentTenant)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _currentTenant = currentTenant;
    }

    public async Task<Result> Handle(UpdateCustomerCommand request, CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();

        Finance.Modules.Receivables.Domain.Customers.Customer? customer = await _repository.FindByIdAsync(tenantId, request.CustomerId, cancellationToken).ConfigureAwait(false);
        if (customer is null)
        {
            return Result.Failure(Error.NotFound("Customer.NotFound", "Customer not found"));
        }

        try
        {
            customer.UpdateName(request.Name);
            await _unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            return Result.Success();
        }
        catch (ArgumentException ex)
        {
            return Result.Failure(Error.Validation("Customer.Invalid", ex.Message));
        }
    }
}
