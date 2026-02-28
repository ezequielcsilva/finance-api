using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Ledgers.Application.Abstractions.Data;
using Finance.Modules.Ledgers.Domain.Reconciliation;

namespace Finance.Modules.Ledgers.Application.Reconciliation.UpdateReconciliationDiscrepancy;

internal sealed class UpdateReconciliationDiscrepancyHandler(
    IReconciliationRepository repository,
    ICurrentTenant currentTenant,
    IUnitOfWork unitOfWork) : ICommandHandler<UpdateReconciliationDiscrepancyCommand>
{
    public async Task<Result> Handle(UpdateReconciliationDiscrepancyCommand request, CancellationToken cancellationToken)
    {
        Guid tenantId = currentTenant.GetRequiredTenantId();

        ReconciliationDiscrepancy? discrepancy = await repository.FindByIdAsync(tenantId, request.Id, cancellationToken).ConfigureAwait(false);
        if (discrepancy is null)
        {
            return Result.Failure(Error.NotFound("ReconciliationDiscrepancy.NotFound", "Discrepancy not found"));
        }

        if (discrepancy.Status != ReconciliationDiscrepancyStatus.Pending)
        {
            return Result.Failure(Error.Validation("ReconciliationDiscrepancy.AlreadyProcessed", "Discrepancy was already reviewed or resolved"));
        }

        if (request.Status == ReconciliationDiscrepancyStatus.Reviewed)
        {
            discrepancy.MarkAsReviewed();
        }
        else if (request.Status == ReconciliationDiscrepancyStatus.Resolved)
        {
            discrepancy.MarkAsResolved();
        }
        else
        {
            return Result.Failure(Error.Validation("ReconciliationDiscrepancy.InvalidStatus", "Status must be Reviewed or Resolved"));
        }

        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Result.Success();
    }
}
