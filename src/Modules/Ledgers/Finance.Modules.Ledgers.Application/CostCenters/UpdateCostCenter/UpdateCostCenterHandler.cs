using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Ledgers.Application.Abstractions.Data;
using Finance.Modules.Ledgers.Domain.CostCenters;

namespace Finance.Modules.Ledgers.Application.CostCenters.UpdateCostCenter;

public sealed class UpdateCostCenterHandler : ICommandHandler<UpdateCostCenterCommand>
{
    private readonly ICostCenterRepository _repository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentTenant _currentTenant;

    public UpdateCostCenterHandler(
        ICostCenterRepository repository,
        IUnitOfWork unitOfWork,
        ICurrentTenant currentTenant)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _currentTenant = currentTenant;
    }

    public async Task<Result> Handle(UpdateCostCenterCommand request, CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();

        CostCenter? costCenter = await _repository.FindByIdAsync(tenantId, request.CostCenterId, cancellationToken).ConfigureAwait(false);
        if (costCenter is null)
        {
            return Result.Failure(Error.NotFound("CostCenter.NotFound", "Cost center not found"));
        }

        string code = request.Code.Trim();
        if (string.IsNullOrEmpty(code))
        {
            return Result.Failure(Error.Validation("CostCenter.InvalidCode", "Code is required"));
        }

        CostCenter? existingByCode = await _repository.FindByCodeAsync(tenantId, code, cancellationToken).ConfigureAwait(false);
        if (existingByCode is not null && existingByCode.Id != costCenter.Id)
        {
            return Result.Failure(Error.Conflict("CostCenter.DuplicateCode", "A cost center with this code already exists"));
        }

        costCenter.Update(request.Name.Trim(), code);
        await _unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        return Result.Success();
    }
}
