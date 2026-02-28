using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Ledgers.Application.Abstractions.Data;
using Finance.Modules.Ledgers.Application.Banks;
using Finance.Modules.Ledgers.Application.FinancialInsights;
using Finance.Modules.Ledgers.Application.LedgerPeriods;
using Finance.Modules.Ledgers.Application.Ledgers.CreateLedger;
using Finance.Modules.Ledgers.Application.Transactions.CreateTransaction;
using Finance.Modules.Ledgers.Domain;
using Finance.Modules.Ledgers.Domain.Ledgers;
using Microsoft.Extensions.DependencyInjection;

namespace Finance.Modules.Ledgers.Application.Accounts.CreateAccount;

public sealed class CreateAccountHandler : ICommandHandler<CreateAccountCommand, Guid>
{
    private readonly IAccountRepository _accountRepository;
    private readonly ITransactionRepository _transactionRepository;
    private readonly IBankRepository _bankRepository;
    private readonly ILedgerRepository _ledgerRepository;
    private readonly ILedgerPeriodRepository _ledgerPeriodRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentTenant _currentTenant;
    private readonly ICurrentUser _currentUser;
    private readonly IServiceScopeFactory _scopeFactory;

    public CreateAccountHandler(
        IAccountRepository accountRepository,
        ITransactionRepository transactionRepository,
        IBankRepository bankRepository,
        ILedgerRepository ledgerRepository,
        ILedgerPeriodRepository ledgerPeriodRepository,
        IUnitOfWork unitOfWork,
        ICurrentTenant currentTenant,
        ICurrentUser currentUser,
        IServiceScopeFactory scopeFactory)
    {
        _accountRepository = accountRepository;
        _transactionRepository = transactionRepository;
        _bankRepository = bankRepository;
        _ledgerRepository = ledgerRepository;
        _ledgerPeriodRepository = ledgerPeriodRepository;
        _unitOfWork = unitOfWork;
        _currentTenant = currentTenant;
        _currentUser = currentUser;
        _scopeFactory = scopeFactory;
    }

    public async Task<Result<Guid>> Handle(CreateAccountCommand request, CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();

        if (request.AccountType == AccountType.CreditCard)
        {
            return await CreateCreditCardAsync(request, tenantId, cancellationToken).ConfigureAwait(false);
        }

        return await CreateNonCreditCardAsync(request, tenantId, cancellationToken).ConfigureAwait(false);
    }

    private async Task<Result<Guid>> CreateCreditCardAsync(
        CreateAccountCommand request,
        Guid tenantId,
        CancellationToken cancellationToken)
    {
        if (!request.ClosingDay.HasValue || !request.DueDay.HasValue || !request.PaymentAccountId.HasValue)
        {
            return Result.Failure<Guid>(Error.Validation(
                "Account.CreditCardFieldsRequired",
                "For credit card accounts, closingDay, dueDay and paymentAccountId are required."));
        }

        Ledger? ledger = await _ledgerRepository.FindByIdAsync(tenantId, request.LedgerId, cancellationToken).ConfigureAwait(false);
        if (ledger is null)
        {
            return Result.Failure<Guid>(Error.NotFound("Ledger.NotFound", "Ledger not found"));
        }

        Account? paymentAccount = await _accountRepository.FindByIdAsync(tenantId, request.PaymentAccountId.Value, cancellationToken).ConfigureAwait(false);
        if (paymentAccount is null)
        {
            return Result.Failure<Guid>(Error.NotFound("Account.NotFound", "Payment account not found"));
        }

        if (paymentAccount.LedgerId != request.LedgerId)
        {
            return Result.Failure<Guid>(Error.Validation("Account.LedgerMismatch", "Payment account must belong to the same ledger"));
        }

        if (request.ClosingDay.Value is < 1 or > 31 || request.DueDay.Value is < 1 or > 31)
        {
            return Result.Failure<Guid>(Error.Validation("Account.InvalidDay", "Closing day and due day must be between 1 and 31"));
        }

        if (request.BankId.HasValue)
        {
            bool bankExists = await _bankRepository.ExistsAsync(request.BankId.Value, cancellationToken).ConfigureAwait(false);
            if (!bankExists)
            {
                return Result.Failure<Guid>(Error.NotFound("Bank.NotFound", "Bank not found"));
            }
        }

        string? agency = string.IsNullOrWhiteSpace(request.Agency) ? null : request.Agency.Trim();
        Account account = Account.CreateCreditCard(
            tenantId,
            request.LedgerId,
            request.Name,
            request.AccountNumber,
            request.ClosingDay.Value,
            request.DueDay.Value,
            request.PaymentAccountId.Value,
            request.CreditLimit,
            request.BankId,
            agency);

        await _accountRepository.AddAsync(account, cancellationToken).ConfigureAwait(false);
        await _unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        _ = Task.Run(async () =>
        {
            try
            {
                using IServiceScope scope = _scopeFactory.CreateScope();
                var orchestrator = scope.ServiceProvider.GetRequiredService<IFinancialInsightsOrchestrator>();
                await orchestrator.RefreshAlertsForTenantAsync(tenantId, FinancialInsightsTrigger.CreateCreditCard, null, CancellationToken.None).ConfigureAwait(false);
            }
            catch
            {
                // Non-blocking fire-and-forget
            }
        }, CancellationToken.None);

        return Result.Success(account.Id);
    }

    private async Task<Result<Guid>> CreateNonCreditCardAsync(
        CreateAccountCommand request,
        Guid tenantId,
        CancellationToken cancellationToken)
    {
        if (request.BankId.HasValue)
        {
            bool bankExists = await _bankRepository.ExistsAsync(request.BankId.Value, cancellationToken).ConfigureAwait(false);
            if (!bankExists)
            {
                return Result.Failure<Guid>(Error.NotFound("Bank.NotFound", "Bank not found"));
            }
        }

        string? agency = string.IsNullOrWhiteSpace(request.Agency) ? null : request.Agency.Trim();
        Account account = Account.Create(
            tenantId,
            request.LedgerId,
            request.Name,
            request.AccountNumber,
            request.AccountType,
            request.BankId,
            agency);

        await _accountRepository.AddAsync(account, cancellationToken).ConfigureAwait(false);
        await _unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        if (request.InitialBalance.HasValue && request.InitialBalance.Value != 0)
        {
            DateTime occurredAt = DateTime.UtcNow;
            bool periodClosed = await _ledgerPeriodRepository.IsPeriodClosedAsync(
                tenantId,
                request.LedgerId,
                occurredAt.Year,
                occurredAt.Month,
                cancellationToken).ConfigureAwait(false);
            if (periodClosed)
            {
                return Result.Failure<Guid>(new Error(
                    "LedgerPeriod.Closed",
                    "Cannot set initial balance: the current period is closed. Reopen the period to add transactions.",
                    ErrorType.Conflict));
            }

            Transaction openingBalanceTransaction = Transaction.Create(
                tenantId,
                account.Id,
                request.InitialBalance.Value,
                "Saldo inicial",
                occurredAt,
                categoryId: null,
                costCenterId: null,
                tags: null,
                _currentUser.UserId);

            await _transactionRepository.AddAsync(openingBalanceTransaction, cancellationToken).ConfigureAwait(false);
            await _unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }

        return Result.Success(account.Id);
    }
}
