using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Pockets.Application.Pockets;

namespace Finance.Modules.Pockets.Application.Pockets.GetPocketTransactions;

public sealed class GetPocketTransactionsHandler : IQueryHandler<GetPocketTransactionsQuery, AccountTransactionsResult>
{
    private readonly IPocketRepository _pocketRepository;
    private readonly IAccountTransactionsReader _accountTransactionsReader;
    private readonly ICurrentTenant _currentTenant;

    public GetPocketTransactionsHandler(
        IPocketRepository pocketRepository,
        IAccountTransactionsReader accountTransactionsReader,
        ICurrentTenant currentTenant)
    {
        _pocketRepository = pocketRepository;
        _accountTransactionsReader = accountTransactionsReader;
        _currentTenant = currentTenant;
    }

    public async Task<Result<AccountTransactionsResult>> Handle(GetPocketTransactionsQuery request, CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();

        Finance.Modules.Pockets.Domain.Pockets.Pocket? pocket = await _pocketRepository.FindByIdAsync(tenantId, request.PocketId, cancellationToken);
        if (pocket is null)
        {
            return Result.Failure<AccountTransactionsResult>(Error.NotFound("Pocket.NotFound", "Pocket not found"));
        }

        int page = Math.Max(1, request.Page);
        int pageSize = Math.Clamp(request.PageSize, 1, 100);

        AccountTransactionsResult result = await _accountTransactionsReader.GetByAccountAsync(
            tenantId,
            pocket.AccountId,
            request.From,
            request.To,
            page,
            pageSize,
            cancellationToken);

        return Result.Success(result);
    }
}
