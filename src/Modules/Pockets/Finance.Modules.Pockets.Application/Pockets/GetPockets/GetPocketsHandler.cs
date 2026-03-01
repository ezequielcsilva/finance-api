using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;

namespace Finance.Modules.Pockets.Application.Pockets.GetPockets;

public sealed class GetPocketsHandler : IQueryHandler<GetPocketsQuery, IReadOnlyList<PocketDto>>
{
    private readonly IPocketRepository _pocketRepository;
    private readonly IAccountBalanceReader _accountBalanceReader;
    private readonly ICurrentTenant _currentTenant;

    public GetPocketsHandler(
        IPocketRepository pocketRepository,
        IAccountBalanceReader accountBalanceReader,
        ICurrentTenant currentTenant)
    {
        _pocketRepository = pocketRepository;
        _accountBalanceReader = accountBalanceReader;
        _currentTenant = currentTenant;
    }

    public async Task<Result<IReadOnlyList<PocketDto>>> Handle(GetPocketsQuery request, CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();

        IReadOnlyList<Domain.Pockets.Pocket> pockets = request.LedgerId.HasValue
            ? await _pocketRepository.GetByLedgerAsync(tenantId, request.LedgerId.Value, cancellationToken)            : await _pocketRepository.GetAllAsync(tenantId, cancellationToken);

        var dtos = new List<PocketDto>(pockets.Count);
        foreach (Domain.Pockets.Pocket p in pockets)
        {
            decimal balance = await _accountBalanceReader.GetBalanceAsync(tenantId, p.AccountId, cancellationToken);
            dtos.Add(new PocketDto(
                p.Id,
                p.LedgerId,
                p.AccountId,
                p.Name,
                p.Description,
                p.Color,
                p.Icon,
                p.TargetAmount,
                p.TargetDate,
                p.IsActive,
                p.IsArchived,
                balance,
                p.CreatedAtUtc));
        }

        return Result.Success<IReadOnlyList<PocketDto>>(dtos);
    }
}
