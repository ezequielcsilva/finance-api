using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Pockets.Application.Pockets.GetPockets;
using Finance.Modules.Pockets.Domain.Pockets;

namespace Finance.Modules.Pockets.Application.Pockets.GetPocket;

internal sealed class GetPocketHandler(
    IPocketRepository pocketRepository,
    IAccountBalanceReader accountBalanceReader,
    ICurrentTenant currentTenant) : IQueryHandler<GetPocketQuery, PocketDto?>
{
    public async Task<Result<PocketDto?>> Handle(GetPocketQuery request, CancellationToken cancellationToken)
    {
        Guid tenantId = currentTenant.GetRequiredTenantId();
        Pocket? pocket = await pocketRepository.FindByIdAsync(tenantId, request.PocketId, cancellationToken);

        if (pocket is null)
        {
            return Result.Success<PocketDto?>(null);
        }

        decimal balance = await accountBalanceReader.GetBalanceAsync(tenantId, pocket.AccountId, cancellationToken);

        PocketDto dto = new(
            pocket.Id,
            pocket.LedgerId,
            pocket.AccountId,
            pocket.Name,
            pocket.Description,
            pocket.Color,
            pocket.Icon,
            pocket.TargetAmount,
            pocket.TargetDate,
            pocket.IsActive,
            pocket.IsArchived,
            balance,
            pocket.CreatedAtUtc);

        return Result.Success<PocketDto?>(dto);
    }
}
