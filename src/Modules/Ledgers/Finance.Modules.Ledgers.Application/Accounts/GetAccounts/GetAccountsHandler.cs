using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;

namespace Finance.Modules.Ledgers.Application.Accounts.GetAccounts;

public sealed class GetAccountsHandler : IQueryHandler<GetAccountsQuery, IReadOnlyList<AccountWithBalanceDto>>
{
    private readonly IAccountWithBalanceReader _reader;
    private readonly ICurrentTenant _currentTenant;

    public GetAccountsHandler(IAccountWithBalanceReader reader, ICurrentTenant currentTenant)
    {
        _reader = reader;
        _currentTenant = currentTenant;
    }

    public async Task<Result<IReadOnlyList<AccountWithBalanceDto>>> Handle(GetAccountsQuery request, CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();

        IReadOnlyList<AccountWithBalanceDto> accounts = await _reader.ReadAsync(tenantId, request.LedgerId, cancellationToken).ConfigureAwait(false);

        return Result.Success(accounts);
    }
}
