using Finance.Common.Domain;
using Finance.Common.Infrastructure.Tenancy;
using Finance.Modules.Ledger.Application.Abstractions.Data;
using Finance.Modules.Ledger.Application.Accounts.CreateAccount;
using Finance.Modules.Ledger.Application.Ledgers.CreateLedger;
using Finance.Modules.Ledger.Domain;

namespace Finance.Modules.Ledger.Application.Accounts.CreateCreditCardAccount;

public sealed class CreateCreditCardAccountHandler : ICreateCreditCardAccountHandler
{
    private readonly IAccountRepository _accountRepository;
    private readonly ILedgerRepository _ledgerRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentTenant _currentTenant;

    public CreateCreditCardAccountHandler(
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

    public async Task<Result<Guid>> Handle(CreateCreditCardAccountCommand command, CancellationToken cancellationToken = default)
    {
        var tenantId = _currentTenant.GetRequiredTenantId();

        var ledger = await _ledgerRepository.FindByIdAsync(tenantId, command.LedgerId, cancellationToken);
        if (ledger is null)
        {
            return Result.Failure<Guid>(Error.NotFound("Ledger.NotFound", "Ledger not found"));
        }

        var paymentAccount = await _accountRepository.FindByIdAsync(tenantId, command.PaymentAccountId, cancellationToken);
        if (paymentAccount is null)
        {
            return Result.Failure<Guid>(Error.NotFound("Account.NotFound", "Payment account not found"));
        }

        if (paymentAccount.LedgerId != command.LedgerId)
        {
            return Result.Failure<Guid>(Error.Failure("Account.LedgerMismatch", "Payment account must belong to the same ledger"));
        }

        if (command.ClosingDay is < 1 or > 31 || command.DueDay is < 1 or > 31)
        {
            return Result.Failure<Guid>(Error.Failure("Account.InvalidDay", "Closing day and due day must be between 1 and 31"));
        }

        var account = Account.CreateCreditCard(
            tenantId,
            command.LedgerId,
            command.Name,
            command.AccountNumber,
            command.ClosingDay,
            command.DueDay,
            command.PaymentAccountId,
            command.CreditLimit);

        await _accountRepository.AddAsync(account, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(account.Id);
    }
}
