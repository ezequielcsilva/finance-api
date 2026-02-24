using Finance.Common.Application.Messaging;
using Finance.Common.Domain;
using Finance.Common.Application.Tenancy;
using Finance.Modules.Ledgers.Application.Abstractions.Data;
using Finance.Modules.Ledgers.Application.Accounts.CreateAccount;
using Finance.Modules.Ledgers.Application.FinancialInsights;
using Finance.Modules.Ledgers.Application.Ledgers.CreateLedger;
using Finance.Modules.Ledgers.Domain;
using Microsoft.Extensions.DependencyInjection;

namespace Finance.Modules.Ledgers.Application.Accounts.CreateCreditCardAccount;

public sealed class CreateCreditCardAccountHandler : ICommandHandler<CreateCreditCardAccountCommand, Guid>
{
    private readonly IAccountRepository _accountRepository;
    private readonly ILedgerRepository _ledgerRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentTenant _currentTenant;
    private readonly IServiceScopeFactory _scopeFactory;

    public CreateCreditCardAccountHandler(
        IAccountRepository accountRepository,
        ILedgerRepository ledgerRepository,
        IUnitOfWork unitOfWork,
        ICurrentTenant currentTenant,
        IServiceScopeFactory scopeFactory)
    {
        _accountRepository = accountRepository;
        _ledgerRepository = ledgerRepository;
        _unitOfWork = unitOfWork;
        _currentTenant = currentTenant;
        _scopeFactory = scopeFactory;
    }

    public async Task<Result<Guid>> Handle(CreateCreditCardAccountCommand request, CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();

        Ledger? ledger = await _ledgerRepository.FindByIdAsync(tenantId, request.LedgerId, cancellationToken);
        if (ledger is null)
        {
            return Result.Failure<Guid>(Error.NotFound("Ledger.NotFound", "Ledger not found"));
        }

        Account? paymentAccount = await _accountRepository.FindByIdAsync(tenantId, request.PaymentAccountId, cancellationToken);
        if (paymentAccount is null)
        {
            return Result.Failure<Guid>(Error.NotFound("Account.NotFound", "Payment account not found"));
        }

        if (paymentAccount.LedgerId != request.LedgerId)
        {
            return Result.Failure<Guid>(Error.Failure("Account.LedgerMismatch", "Payment account must belong to the same ledger"));
        }

        if (request.ClosingDay is < 1 or > 31 || request.DueDay is < 1 or > 31)
        {
            return Result.Failure<Guid>(Error.Failure("Account.InvalidDay", "Closing day and due day must be between 1 and 31"));
        }

        string? bank = string.IsNullOrWhiteSpace(request.Bank) ? null : request.Bank.Trim();
        string? agency = string.IsNullOrWhiteSpace(request.Agency) ? null : request.Agency.Trim();
        Account account = Account.CreateCreditCard(
            tenantId,
            request.LedgerId,
            request.Name,
            request.AccountNumber,
            request.ClosingDay,
            request.DueDay,
            request.PaymentAccountId,
            request.CreditLimit,
            bank,
            agency);

        await _accountRepository.AddAsync(account, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _ = Task.Run(async () =>
        {
            try
            {
                using IServiceScope scope = _scopeFactory.CreateScope();
                IFinancialInsightsOrchestrator orchestrator = scope.ServiceProvider.GetRequiredService<IFinancialInsightsOrchestrator>();
                await orchestrator.RefreshAlertsForTenantAsync(tenantId, FinancialInsightsTrigger.CreateCreditCard, null, CancellationToken.None);
            }
            catch
            {
                // Non-blocking fire-and-forget
            }
        }, CancellationToken.None);

        return Result.Success(account.Id);
    }
}
