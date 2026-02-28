using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Receivables.Application.Abstractions.Data;
using Finance.Modules.Receivables.Domain.Customers;

namespace Finance.Modules.Receivables.Application.Customers.CreateCustomer;

public sealed class CreateCustomerHandler : ICommandHandler<CreateCustomerCommand, Guid>
{
    private readonly ICustomerRepository _repository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentTenant _currentTenant;

    public CreateCustomerHandler(ICustomerRepository repository, IUnitOfWork unitOfWork, ICurrentTenant currentTenant)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _currentTenant = currentTenant;
    }

    public async Task<Result<Guid>> Handle(CreateCustomerCommand request, CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();

        try
        {
            var customer = Customer.Create(tenantId, request.Name);
            await _repository.AddAsync(customer, cancellationToken).ConfigureAwait(false);
            await _unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            return Result.Success(customer.Id);
        }
        catch (ArgumentException ex)
        {
            return Result.Failure<Guid>(Error.Validation("Customer.Invalid", ex.Message));
        }
    }
}
