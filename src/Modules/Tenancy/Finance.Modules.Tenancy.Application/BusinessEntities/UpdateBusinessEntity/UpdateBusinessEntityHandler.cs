using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Tenancy.Application.Abstractions.Data;
using BusinessEntity = Finance.Modules.Tenancy.Domain.BusinessEntities.BusinessEntity;

namespace Finance.Modules.Tenancy.Application.BusinessEntities.UpdateBusinessEntity;

public sealed class UpdateBusinessEntityHandler : ICommandHandler<UpdateBusinessEntityCommand>
{
    private readonly IBusinessEntityRepository _repository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentTenant _currentTenant;

    public UpdateBusinessEntityHandler(
        IBusinessEntityRepository repository,
        IUnitOfWork unitOfWork,
        ICurrentTenant currentTenant)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _currentTenant = currentTenant;
    }

    public async Task<Result> Handle(UpdateBusinessEntityCommand request, CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();

        BusinessEntity? entity = await _repository.FindByIdAsync(tenantId, request.Id, cancellationToken);
        if (entity is null)
        {
            return Result.Failure(Error.NotFound("BusinessEntity", request.Id.ToString()));
        }

        entity.Update(request.Name, request.Document, request.IsActive);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
