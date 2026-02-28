using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Ledgers.Application.Abstractions.Data;
using Finance.Modules.Ledgers.Application.TransferPlans;
using Finance.Modules.Ledgers.Domain;

namespace Finance.Modules.Ledgers.Application.TransferPlans.UpdateTransferPlan;

public sealed class UpdateTransferPlanHandler : ICommandHandler<UpdateTransferPlanCommand>
{
    private readonly ITransferPlanRepository _repository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentTenant _currentTenant;
    private readonly ICurrentUser _currentUser;

    public UpdateTransferPlanHandler(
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

    public async Task<Result> Handle(UpdateTransferPlanCommand request, CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();

        TransferPlan? transferPlan = await _repository.FindByIdAsync(tenantId, request.TransferPlanId, cancellationToken).ConfigureAwait(false);
        if (transferPlan is null)
        {
            return Result.Failure(Error.NotFound("TransferPlan.NotFound", "Transfer plan not found"));
        }

        if (request.DayOfMonth is < 1 or > 31)
        {
            return Result.Failure(Error.Validation("TransferPlan.InvalidDay", "Day of month must be between 1 and 31"));
        }

        transferPlan.Update(
            request.DayOfMonth,
            request.AmountType,
            request.FixedAmount,
            request.IsEnabled);
        transferPlan.RaiseUpdated(_currentUser.UserId);

        await _unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        return Result.Success();
    }
}
