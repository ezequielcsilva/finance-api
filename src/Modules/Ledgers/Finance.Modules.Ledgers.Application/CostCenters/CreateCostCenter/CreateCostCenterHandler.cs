using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Ledgers.Application.Abstractions.Data;
using Finance.Modules.Ledgers.Domain.CostCenters;

namespace Finance.Modules.Ledgers.Application.CostCenters.CreateCostCenter;

public sealed class CreateCostCenterHandler : ICommandHandler<CreateCostCenterCommand, Guid>
{
    private readonly ICostCenterRepository _repository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentTenant _currentTenant;

    public CreateCostCenterHandler(
        ICostCenterRepository repository,
        IUnitOfWork unitOfWork,
        ICurrentTenant currentTenant)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _currentTenant = currentTenant;
    }

    public async Task<Result<Guid>> Handle(CreateCostCenterCommand request, CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();

        var code = request.Code.Trim();
        if (string.IsNullOrEmpty(code))
        {
            return Result.Failure<Guid>(Error.Validation("CostCenter.InvalidCode", "Code is required"));
        }

        CostCenter? existing = await _repository.FindByCodeAsync(tenantId, code, cancellationToken).ConfigureAwait(false);
        if (existing is not null)
        {
            return Result.Failure<Guid>(Error.Conflict("CostCenter.DuplicateCode", "A cost center with this code already exists"));
        }

        CostCenter costCenter = CostCenter.Create(
            tenantId,
            request.Name.Trim(),
            code);

        await _repository.AddAsync(costCenter, cancellationToken).ConfigureAwait(false);
        await _unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        return Result.Success(costCenter.Id);
    }
}
