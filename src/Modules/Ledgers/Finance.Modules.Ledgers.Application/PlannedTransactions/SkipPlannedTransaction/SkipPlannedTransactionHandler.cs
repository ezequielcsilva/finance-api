using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Ledgers.Application.Abstractions.Data;
using Finance.Modules.Ledgers.Application.PlannedTransactions;
using Finance.Modules.Ledgers.Domain;

namespace Finance.Modules.Ledgers.Application.PlannedTransactions.SkipPlannedTransaction;

public sealed class SkipPlannedTransactionHandler : ICommandHandler<SkipPlannedTransactionCommand>
{
    private readonly IPlannedTransactionRepository _plannedTransactionRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentTenant _currentTenant;

    public SkipPlannedTransactionHandler(
        IPlannedTransactionRepository plannedTransactionRepository,
        IUnitOfWork unitOfWork,
        ICurrentTenant currentTenant)
    {
        _plannedTransactionRepository = plannedTransactionRepository;
        _unitOfWork = unitOfWork;
        _currentTenant = currentTenant;
    }

    public async Task<Result> Handle(SkipPlannedTransactionCommand request, CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();

        PlannedTransaction? planned = await _plannedTransactionRepository.FindByIdAsync(tenantId, request.PlannedTransactionId, cancellationToken);
        if (planned is null)
        {
            return Result.Failure(Error.NotFound("PlannedTransaction.NotFound", "Planned transaction not found"));
        }

        if (planned.Status != PlannedTransactionStatus.Planned)
        {
            return Result.Failure(Error.Validation("PlannedTransaction.Invalid", "Only planned transactions can be skipped"));
        }

        planned.MarkAsSkipped();
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
