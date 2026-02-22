using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Receivables.Application.Abstractions.Data;
using Finance.Modules.Receivables.Domain.Receivables;

namespace Finance.Modules.Receivables.Application.Receivables.CancelReceivable;

public sealed class CancelReceivableHandler : ICommandHandler<CancelReceivableCommand>
{
    private readonly IReceivableRepository _repository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentTenant _currentTenant;

    public CancelReceivableHandler(
        IReceivableRepository repository,
        IUnitOfWork unitOfWork,
        ICurrentTenant currentTenant)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _currentTenant = currentTenant;
    }

    public async Task<Result> Handle(CancelReceivableCommand request, CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();

        Receivable? receivable = await _repository.FindByIdAsync(tenantId, request.ReceivableId, cancellationToken);
        if (receivable is null)
        {
            return Result.Failure(Error.NotFound("Receivable.NotFound", "Receivable not found"));
        }

        try
        {
            receivable.Cancel();
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Result.Success();
        }
        catch (InvalidOperationException ex)
        {
            return Result.Failure(Error.Validation("Receivable.CannotCancel", ex.Message));
        }
    }
}
