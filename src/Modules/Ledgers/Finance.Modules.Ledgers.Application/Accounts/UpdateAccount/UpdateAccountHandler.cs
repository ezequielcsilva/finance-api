using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Ledgers.Application.Abstractions.Data;
using Finance.Modules.Ledgers.Application.Banks;
using Finance.Modules.Ledgers.Application.Accounts.CreateAccount;
using Finance.Modules.Ledgers.Domain;

namespace Finance.Modules.Ledgers.Application.Accounts.UpdateAccount;

public sealed class UpdateAccountHandler : ICommandHandler<UpdateAccountCommand>
{
    private readonly IAccountRepository _repository;
    private readonly IBankRepository _bankRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentTenant _currentTenant;
    private readonly ICurrentUser _currentUser;

    public UpdateAccountHandler(
        IAccountRepository repository,
        IBankRepository bankRepository,
        IUnitOfWork unitOfWork,
        ICurrentTenant currentTenant,
        ICurrentUser currentUser)
    {
        _repository = repository;
        _bankRepository = bankRepository;
        _unitOfWork = unitOfWork;
        _currentTenant = currentTenant;
        _currentUser = currentUser;
    }

    public async Task<Result> Handle(UpdateAccountCommand request, CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();

        Account? account = await _repository.FindByIdAsync(tenantId, request.AccountId, cancellationToken).ConfigureAwait(false);
        if (account is null)
        {
            return Result.Failure(Error.NotFound("Account.NotFound", "Account not found"));
        }

        try
        {
            bool updateBank = request.BankId.HasValue || request.ClearBank;
            if (request.BankId.HasValue)
            {
                bool bankExists = await _bankRepository.ExistsAsync(request.BankId.Value, cancellationToken).ConfigureAwait(false);
                if (!bankExists)
                {
                    return Result.Failure(Error.NotFound("Bank.NotFound", "Bank not found"));
                }
            }

            account.Update(
                request.Name,
                request.AccountNumber,
                request.BankId,
                updateBank,
                request.Agency,
                request.ClosingDay,
                request.DueDay,
                request.PaymentAccountId,
                request.CreditLimit);
            account.RaiseUpdated(_currentUser.UserId);
            await _unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

            return Result.Success();
        }
        catch (ArgumentException ex)
        {
            return Result.Failure(Error.Validation("Account.Invalid", ex.Message));
        }
    }
}
