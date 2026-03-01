using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Pockets.Application.Abstractions.Data;
using Finance.Modules.Pockets.Application.Pockets;

namespace Finance.Modules.Pockets.Application.Pockets.DeletePocket;

public sealed class DeletePocketHandler : ICommandHandler<DeletePocketCommand>
{
    private readonly IPocketRepository _pocketRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentTenant _currentTenant;

    public DeletePocketHandler(
        IPocketRepository pocketRepository,
        IUnitOfWork unitOfWork,
        ICurrentTenant currentTenant)
    {
        _pocketRepository = pocketRepository;
        _unitOfWork = unitOfWork;
        _currentTenant = currentTenant;
    }

    public async Task<Result> Handle(DeletePocketCommand request, CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();

        Finance.Modules.Pockets.Domain.Pockets.Pocket? pocket = await _pocketRepository.FindByIdAsync(tenantId, request.Id, cancellationToken);
        if (pocket is null)
        {
            return Result.Failure(Error.NotFound("Pocket.NotFound", "Pocket not found"));
        }

        pocket.Archive();
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
