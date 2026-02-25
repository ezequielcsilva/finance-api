using Finance.Common.Application.Messaging;
using Finance.Common.Domain;
using Finance.Common.Application.Tenancy;
using Finance.Modules.Ledgers.Application.Abstractions.Data;
using Finance.Modules.Ledgers.Application.Accounts.CreateAccount;
using Finance.Modules.Ledgers.Application.FinancialInsights;
using Finance.Modules.Ledgers.Application.Ledgers.CreateLedger;
using Finance.Modules.Ledgers.Domain;
using Microsoft.Extensions.DependencyInjection;

namespace Finance.Modules.Ledgers.Application.Bills.CreateBill;

public sealed class CreateBillHandler : ICommandHandler<CreateBillCommand, Guid>
{
    private readonly IBillRepository _billRepository;
    private readonly IAccountRepository _accountRepository;
    private readonly ILedgerRepository _ledgerRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentTenant _currentTenant;
    private readonly ICurrentUser _currentUser;
    private readonly IServiceScopeFactory _scopeFactory;

    public CreateBillHandler(
        IBillRepository billRepository,
        IAccountRepository accountRepository,
        ILedgerRepository ledgerRepository,
        IUnitOfWork unitOfWork,
        ICurrentTenant currentTenant,
        ICurrentUser currentUser,
        IServiceScopeFactory scopeFactory)
    {
        _billRepository = billRepository;
        _accountRepository = accountRepository;
        _ledgerRepository = ledgerRepository;
        _unitOfWork = unitOfWork;
        _currentTenant = currentTenant;
        _currentUser = currentUser;
        _scopeFactory = scopeFactory;
    }

    public async Task<Result<Guid>> Handle(CreateBillCommand request, CancellationToken cancellationToken)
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

        if (paymentAccount.AccountType != AccountType.CreditCard)
        {
            return Result.Failure<Guid>(Error.Validation(
                "Bill.PaymentAccountTypeInvalid",
                "Recurring bills are only allowed for credit card accounts"));
        }

        if (paymentAccount.LedgerId != request.LedgerId)
        {
            return Result.Failure<Guid>(Error.Failure("Account.LedgerMismatch", "Payment account must belong to the bill ledger"));
        }

        if (request.DueDay is < 1 or > 31)
        {
            return Result.Failure<Guid>(Error.Failure("Bill.InvalidDueDay", "Due day must be between 1 and 31"));
        }

        var bill = Bill.Create(
            tenantId,
            request.LedgerId,
            request.Name,
            request.Amount,
            request.DueDay,
            request.Frequency,
            request.Category,
            request.IsEssential,
            request.PaymentAccountId,
            _currentUser.UserId);

        await _billRepository.AddAsync(bill, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _ = Task.Run(async () =>
        {
            try
            {
                using IServiceScope scope = _scopeFactory.CreateScope();
                IFinancialInsightsOrchestrator orchestrator = scope.ServiceProvider.GetRequiredService<IFinancialInsightsOrchestrator>();
                await orchestrator.RefreshAlertsForTenantAsync(tenantId, FinancialInsightsTrigger.CreateBill, null, CancellationToken.None);
            }
            catch
            {
                // Non-blocking fire-and-forget
            }
        }, CancellationToken.None);

        return Result.Success(bill.Id);
    }
}
