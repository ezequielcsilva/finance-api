using Finance.Common.Application.Validation;
using Finance.Modules.Cash.Application.Abstractions.Data;
using Finance.Modules.Cash.Domain.Accounts;

namespace Finance.Modules.Cash.Infrastructure.Validation;

internal sealed class AccountExistenceValidator : IAccountExistenceValidator
{
    private readonly IAccountRepository _accountRepository;

    public AccountExistenceValidator(IAccountRepository accountRepository)
    {
        _accountRepository = accountRepository;
    }

    public async Task<bool> ExistsAsync(Guid tenantId, Guid accountId, CancellationToken cancellationToken = default)
    {
        Account? account = await _accountRepository.FindByIdAsync(tenantId, accountId, cancellationToken);
        return account is not null;
    }
}
