using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Cash.Application.Abstractions.Data;
using Finance.Modules.Cash.Domain.Accounts;

namespace Finance.Modules.Cash.Application.Accounts.UpdateAccount;

public sealed class UpdateAccountHandler : ICommandHandler<UpdateAccountCommand>
{
    private readonly IAccountRepository _accountRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentTenant _currentTenant;

    public UpdateAccountHandler(
        IAccountRepository accountRepository,
        IUnitOfWork unitOfWork,
        ICurrentTenant currentTenant)
    {
        _accountRepository = accountRepository;
        _unitOfWork = unitOfWork;
        _currentTenant = currentTenant;
    }

    public async Task<Result> Handle(UpdateAccountCommand request, CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();

        Account? account = await _accountRepository.FindByIdAsync(tenantId, request.Id, cancellationToken);
        if (account is null)
        {
            return Result.Failure(Error.NotFound("Account.NotFound", "Account not found"));
        }

        account.Update(
            name: request.Name,
            accountNumber: request.AccountNumber,
            bankId: request.BankId,
            updateBank: request.BankId.HasValue,
            agency: request.Agency,
            color: request.Color,
            icon: request.Icon,
            currencyCode: request.CurrencyCode);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
