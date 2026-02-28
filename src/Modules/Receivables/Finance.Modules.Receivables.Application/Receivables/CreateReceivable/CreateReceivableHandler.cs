using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Ledgers.Application.Ledgers.CreateLedger;
using Finance.Modules.Ledgers.Domain.Ledgers;
using Finance.Modules.Receivables.Application.Abstractions.Data;
using Finance.Modules.Receivables.Application.Customers;
using Finance.Modules.Receivables.Domain.Customers;
using Finance.Modules.Receivables.Domain.Receivables;

namespace Finance.Modules.Receivables.Application.Receivables.CreateReceivable;

public sealed class CreateReceivableHandler : ICommandHandler<CreateReceivableCommand, Guid>
{
    private readonly IReceivableRepository _repository;
    private readonly ILedgerRepository _ledgerRepository;
    private readonly ICustomerRepository _customerRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentTenant _currentTenant;

    public CreateReceivableHandler(
        IReceivableRepository repository,
        ILedgerRepository ledgerRepository,
        ICustomerRepository customerRepository,
        IUnitOfWork unitOfWork,
        ICurrentTenant currentTenant)
    {
        _repository = repository;
        _ledgerRepository = ledgerRepository;
        _customerRepository = customerRepository;
        _unitOfWork = unitOfWork;
        _currentTenant = currentTenant;
    }

    public async Task<Result<Guid>> Handle(CreateReceivableCommand request, CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();

        Ledger? ledger = await _ledgerRepository.FindByIdAsync(tenantId, request.LedgerId, cancellationToken).ConfigureAwait(false);
        if (ledger is null)
        {
            return Result.Failure<Guid>(Error.NotFound("Ledger.NotFound", "Ledger not found"));
        }

        Customer? customer = await _customerRepository.FindByIdAsync(tenantId, request.CustomerId, cancellationToken).ConfigureAwait(false);
        if (customer is null)
        {
            return Result.Failure<Guid>(Error.NotFound("Customer.NotFound", "Customer not found"));
        }

        try
        {
            var receivable = Receivable.Create(
                tenantId,
                request.LedgerId,
                request.CustomerId,
                request.Description,
                request.Amount,
                request.DueDate,
                request.IssuedAtUtc);

            await _repository.AddAsync(receivable, cancellationToken).ConfigureAwait(false);
            await _unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

            return Result.Success(receivable.Id);
        }
        catch (ArgumentException ex)
        {
            return Result.Failure<Guid>(Error.Validation("Receivable.Invalid", ex.Message));
        }
    }
}
