using Finance.Common.Application.Cash;
using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Tenancy.Application.Abstractions.Data;
using Finance.Modules.Tenancy.Domain.BusinessEntities;

namespace Finance.Modules.Tenancy.Application.BusinessEntities.CreateBusinessEntity;

public sealed class CreateBusinessEntityHandler : ICommandHandler<CreateBusinessEntityCommand, Guid>
{
    private readonly IBusinessEntityRepository _repository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICashLedgerProvisioningService _ledgerProvisioning;
    private readonly ICurrentTenant _currentTenant;

    public CreateBusinessEntityHandler(
        IBusinessEntityRepository repository,
        IUnitOfWork unitOfWork,
        ICashLedgerProvisioningService ledgerProvisioning,
        ICurrentTenant currentTenant)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _ledgerProvisioning = ledgerProvisioning;
        _currentTenant = currentTenant;
    }

    public async Task<Result<Guid>> Handle(CreateBusinessEntityCommand request, CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();

        var entity = BusinessEntity.Create(tenantId, request.Name, request.Document);
        await _repository.AddAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _ = await _ledgerProvisioning.EnsureBusinessLedgerForEntityAsync(
            tenantId,
            entity.Id,
            entity.Name,
            cancellationToken);

        return Result.Success(entity.Id);
    }
}
