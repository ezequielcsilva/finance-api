using Finance.Common.Application.Tenancy;
using Finance.Modules.Cash.Application.Abstractions.Data;
using Finance.Modules.Cash.Domain.Accounts;
using Finance.Modules.Pockets.Application.Pockets;

namespace Finance.Modules.Cash.Infrastructure.Accounts;

internal sealed class CreatePocketAccountService : ICreatePocketAccountService
{
    private readonly IAccountRepository _accountRepository;
    private readonly ILedgerRepository _ledgerRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentTenant _currentTenant;

    public CreatePocketAccountService(
        IAccountRepository accountRepository,
        ILedgerRepository ledgerRepository,
        IUnitOfWork unitOfWork,
        ICurrentTenant currentTenant)
    {
        _accountRepository = accountRepository;
        _ledgerRepository = ledgerRepository;
        _unitOfWork = unitOfWork;
        _currentTenant = currentTenant;
    }

    public async Task<Guid> CreateAsync(
        Guid tenantId,
        Guid ledgerId,
        Guid fundingAccountId,
        string name,
        CancellationToken cancellationToken = default)
    {
        _ = _currentTenant.GetRequiredTenantId();

        Domain.Ledgers.Ledger? ledger = await _ledgerRepository.FindByIdAsync(tenantId, ledgerId, cancellationToken);
        if (ledger is null)
        {
            throw new InvalidOperationException("Ledger not found");
        }

        Account? fundingAccount = await _accountRepository.FindByIdAsync(tenantId, fundingAccountId, cancellationToken);
        if (fundingAccount is null)
        {
            throw new InvalidOperationException("Funding account not found");
        }

        if (fundingAccount.LedgerId != ledgerId)
        {
            throw new InvalidOperationException("Funding account must belong to the same ledger");
        }

        if (fundingAccount.AccountType == AccountType.Pocket)
        {
            throw new InvalidOperationException("Funding account cannot be a Pocket");
        }

        var pocketAccount = Account.CreatePocketAccount(tenantId, ledgerId, fundingAccountId, name);
        await _accountRepository.AddAsync(pocketAccount, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return pocketAccount.Id;
    }
}
