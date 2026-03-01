using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Pockets.Application.Abstractions.Data;
using Finance.Modules.Pockets.Domain.Pockets;

namespace Finance.Modules.Pockets.Application.Pockets.CreatePocket;

public sealed class CreatePocketHandler : ICommandHandler<CreatePocketCommand, CreatePocketResult>
{
    private readonly ICreatePocketAccountService _createPocketAccountService;
    private readonly IPocketRepository _pocketRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentTenant _currentTenant;

    public CreatePocketHandler(
        ICreatePocketAccountService createPocketAccountService,
        IPocketRepository pocketRepository,
        IUnitOfWork unitOfWork,
        ICurrentTenant currentTenant)
    {
        _createPocketAccountService = createPocketAccountService;
        _pocketRepository = pocketRepository;
        _unitOfWork = unitOfWork;
        _currentTenant = currentTenant;
    }

    public async Task<Result<CreatePocketResult>> Handle(CreatePocketCommand request, CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();

        if (string.IsNullOrWhiteSpace(request.Name))
        {
            return Result.Failure<CreatePocketResult>(Error.Validation("Pocket.NameRequired", "Pocket name is required"));
        }

        Guid accountId = await _createPocketAccountService.CreateAsync(
            tenantId,
            request.LedgerId,
            request.FundingAccountId,
            request.Name.Trim(),
            cancellationToken);

        var pocket = Pocket.Create(
            tenantId,
            request.LedgerId,
            accountId,
            request.Name.Trim(),
            request.Description?.Trim(),
            request.Color?.Trim(),
            request.Icon?.Trim(),
            request.TargetAmount,
            request.TargetDate);

        await _pocketRepository.AddAsync(pocket, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(new CreatePocketResult(pocket.Id, accountId));
    }
}
