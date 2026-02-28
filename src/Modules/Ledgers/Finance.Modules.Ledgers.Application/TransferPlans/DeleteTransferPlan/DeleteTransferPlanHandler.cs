using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Ledgers.Application.Abstractions.Data;
using Finance.Modules.Ledgers.Application.TransferPlans;
using Finance.Modules.Ledgers.Domain;

namespace Finance.Modules.Ledgers.Application.TransferPlans.DeleteTransferPlan;

public sealed class DeleteTransferPlanHandler : ICommandHandler<DeleteTransferPlanCommand>
{
    private readonly ITransferPlanRepository _repository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentTenant _currentTenant;
    private readonly ICurrentUser _currentUser;

    public DeleteTransferPlanHandler(
        ITransferPlanRepository repository,
        IUnitOfWork unitOfWork,
        ICurrentTenant currentTenant,
        ICurrentUser currentUser)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _currentTenant = currentTenant;
        _currentUser = currentUser;
    }

    public async Task<Result> Handle(DeleteTransferPlanCommand request, CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();

        TransferPlan? transferPlan = await _repository.FindByIdAsync(tenantId, request.TransferPlanId, cancellationToken).ConfigureAwait(false);
        if (transferPlan is null)
        {
            return Result.Failure(Error.NotFound("TransferPlan.NotFound", "Transfer plan not found"));
        }

        transferPlan.PrepareForDeletion(_currentUser.UserId);
        _repository.Remove(transferPlan);
        await _unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        return Result.Success();
    }
}
