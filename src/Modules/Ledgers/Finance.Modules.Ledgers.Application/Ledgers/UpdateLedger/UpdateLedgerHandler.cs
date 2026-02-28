using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Ledgers.Application.Abstractions.Data;
using Finance.Modules.Ledgers.Application.Ledgers.CreateLedger;
using Finance.Modules.Ledgers.Domain.Ledgers;

namespace Finance.Modules.Ledgers.Application.Ledgers.UpdateLedger;

public sealed class UpdateLedgerHandler : ICommandHandler<UpdateLedgerCommand>
{
    private readonly ILedgerRepository _repository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentTenant _currentTenant;
    private readonly ICurrentUser _currentUser;

    public UpdateLedgerHandler(
        ILedgerRepository repository,
        IUnitOfWork unitOfWork,
        ICurrentTenant currentTenant,
        ICurrentUser currentUser)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _currentTenant = currentTenant;
        _currentUser = currentUser;
    }

    public async Task<Result> Handle(UpdateLedgerCommand request, CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();

        Ledger? ledger = await _repository.FindByIdAsync(tenantId, request.LedgerId, cancellationToken).ConfigureAwait(false);
        if (ledger is null)
        {
            return Result.Failure(Error.NotFound("Ledger.NotFound", "Ledger not found"));
        }

        try
        {
            ledger.UpdateName(request.Name);
            ledger.RaiseUpdated(_currentUser.UserId);
            await _unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

            return Result.Success();
        }
        catch (ArgumentException ex)
        {
            return Result.Failure(Error.Validation("Ledger.Invalid", ex.Message));
        }
    }
}
