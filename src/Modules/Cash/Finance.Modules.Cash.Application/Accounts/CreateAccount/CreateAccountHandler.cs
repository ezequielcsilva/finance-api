using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Cash.Application.Abstractions.Data;
using Finance.Modules.Cash.Domain.Accounts;
using Finance.Modules.Cash.Domain.LedgerPeriods;
using Finance.Modules.Cash.Domain.Transactions;

namespace Finance.Modules.Cash.Application.Accounts.CreateAccount;

public sealed class CreateAccountHandler : ICommandHandler<CreateAccountCommand, Guid>
{
    private readonly IAccountRepository _accountRepository;
    private readonly ITransactionRepository _transactionRepository;
    private readonly IBankRepository _bankRepository;
    private readonly ILedgerPeriodRepository _ledgerPeriodRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentTenant _currentTenant;

    public CreateAccountHandler(
        IAccountRepository accountRepository,
        ITransactionRepository transactionRepository,
        IBankRepository bankRepository,
        ILedgerPeriodRepository ledgerPeriodRepository,
        IUnitOfWork unitOfWork,
        ICurrentTenant currentTenant)
    {
        _accountRepository = accountRepository;
        _transactionRepository = transactionRepository;
        _bankRepository = bankRepository;
        _ledgerPeriodRepository = ledgerPeriodRepository;
        _unitOfWork = unitOfWork;
        _currentTenant = currentTenant;
    }

    public async Task<Result<Guid>> Handle(CreateAccountCommand request, CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();

        // Cash module supports only Checking, Savings, Investment (no Pocket, no CreditCard)
        // AccountType enum validation is implicit - invalid values would fail at serialization

        if (request.BankId.HasValue)
        {
            bool bankExists = await _bankRepository.ExistsAsync(request.BankId.Value, cancellationToken);
            if (!bankExists)
            {
                return Result.Failure<Guid>(Error.NotFound("Bank.NotFound", "Bank not found"));
            }
        }

        string? agency = string.IsNullOrWhiteSpace(request.Agency) ? null : request.Agency.Trim();
        var account = Account.Create(
            tenantId,
            request.LedgerId,
            request.Name,
            request.AccountNumber,
            request.AccountType,
            request.BankId,
            agency);

        await _accountRepository.AddAsync(account, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        if (request.InitialBalance.HasValue && request.InitialBalance.Value != 0)
        {
            DateTime occurredAt = DateTime.UtcNow;
            bool periodClosed = await _ledgerPeriodRepository.IsPeriodClosedAsync(
                tenantId,
                request.LedgerId,
                occurredAt.Year,
                occurredAt.Month,
                cancellationToken);
            if (periodClosed)
            {
                return Result.Failure<Guid>(new Error(
                    "LedgerPeriod.Closed",
                    "Cannot set initial balance: the current period is closed. Reopen the period to add transactions.",
                    ErrorType.Conflict));
            }

            var openingBalanceTransaction = Transaction.Create(
                tenantId,
                account.Id,
                request.InitialBalance.Value,
                "Saldo inicial",
                occurredAt,
                categoryId: null,
                notes: null);

            await _transactionRepository.AddAsync(openingBalanceTransaction, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        return Result.Success(account.Id);
    }
}
