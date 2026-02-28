using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Ledgers.Application.Abstractions.Data;
using Finance.Modules.Ledgers.Application.Accounts.CreateAccount;
using Finance.Modules.Ledgers.Application.Bills;
using Finance.Modules.Ledgers.Application.Transactions.CreateTransaction;
using Finance.Modules.Ledgers.Domain;

namespace Finance.Modules.Ledgers.Application.Accounts.DeleteAccount;

public sealed class DeleteAccountHandler : ICommandHandler<DeleteAccountCommand>
{
    private readonly IAccountRepository _accountRepository;
    private readonly ITransactionRepository _transactionRepository;
    private readonly IBillRepository _billRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentTenant _currentTenant;
    private readonly ICurrentUser _currentUser;

    public DeleteAccountHandler(
        IAccountRepository accountRepository,
        ITransactionRepository transactionRepository,
        IBillRepository billRepository,
        IUnitOfWork unitOfWork,
        ICurrentTenant currentTenant,
        ICurrentUser currentUser)
    {
        _accountRepository = accountRepository;
        _transactionRepository = transactionRepository;
        _billRepository = billRepository;
        _unitOfWork = unitOfWork;
        _currentTenant = currentTenant;
        _currentUser = currentUser;
    }

    public async Task<Result> Handle(DeleteAccountCommand request, CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();

        Account? account = await _accountRepository.FindByIdAsync(tenantId, request.AccountId, cancellationToken).ConfigureAwait(false);
        if (account is null)
        {
            return Result.Failure(Error.NotFound("Account.NotFound", "Account not found"));
        }

        bool hasTransactions = await _transactionRepository.ExistsByAccountAsync(tenantId, request.AccountId, cancellationToken).ConfigureAwait(false);
        if (hasTransactions)
        {
            decimal balance = await _transactionRepository.GetBalanceByAccountAsync(tenantId, request.AccountId, cancellationToken).ConfigureAwait(false);
            if (balance != 0)
            {
                return Result.Failure(Error.Conflict(
                    "Account.HasNonZeroBalance",
                    "Só é possível excluir conta sem lançamentos ou com saldo zerado (conta fechada)."));
            }

            await _transactionRepository.DeleteAllByAccountAsync(tenantId, request.AccountId, cancellationToken).ConfigureAwait(false);
        }

        bool isPaymentAccount = await _billRepository.ExistsByPaymentAccountAsync(tenantId, request.AccountId, cancellationToken).ConfigureAwait(false);
        if (isPaymentAccount)
        {
            return Result.Failure(Error.Conflict("Account.IsPaymentAccount", "Cannot delete account that is used as payment account for bills"));
        }

        bool isReferencedAsPayment = await _accountRepository.IsReferencedAsPaymentAccountAsync(tenantId, request.AccountId, cancellationToken).ConfigureAwait(false);
        if (isReferencedAsPayment)
        {
            return Result.Failure(Error.Conflict("Account.IsCreditCardPaymentAccount", "Cannot delete account that is used as payment account for credit cards"));
        }

        account.PrepareForDeletion(_currentUser.UserId);
        _accountRepository.Remove(account);
        await _unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        return Result.Success();
    }
}
