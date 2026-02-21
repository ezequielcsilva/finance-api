using Finance.Common.Domain;
using Finance.Common.Infrastructure.Tenancy;
using Finance.Modules.Ledger.Application.Accounts.CreateAccount;
using Finance.Modules.Ledger.Application.Abstractions.Data;
using Finance.Modules.Ledger.Application.Bills;
using Finance.Modules.Ledger.Application.FinancialInsights;
using Finance.Modules.Ledger.Application.Ledgers.CreateLedger;
using Finance.Modules.Ledger.Domain;
using Microsoft.Extensions.DependencyInjection;

namespace Finance.Modules.Ledger.Application.Bills.CreateBill;

public sealed class CreateBillHandler : ICreateBillHandler
{
    private readonly IBillRepository _billRepository;
    private readonly IAccountRepository _accountRepository;
    private readonly ILedgerRepository _ledgerRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentTenant _currentTenant;
    private readonly IServiceScopeFactory _scopeFactory;

    public CreateBillHandler(
        IBillRepository billRepository,
        IAccountRepository accountRepository,
        ILedgerRepository ledgerRepository,
        IUnitOfWork unitOfWork,
        ICurrentTenant currentTenant,
        IServiceScopeFactory scopeFactory)
    {
        _billRepository = billRepository;
        _accountRepository = accountRepository;
        _ledgerRepository = ledgerRepository;
        _unitOfWork = unitOfWork;
        _currentTenant = currentTenant;
        _scopeFactory = scopeFactory;
    }

    public async Task<Result<Guid>> Handle(CreateBillCommand command, CancellationToken cancellationToken = default)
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
            return Result.Failure<Guid>(Error.Failure("Account.LedgerMismatch", "Payment account must belong to the bill ledger"));
        }

        if (command.DueDay is < 1 or > 31)
        {
            return Result.Failure<Guid>(Error.Failure("Bill.InvalidDueDay", "Due day must be between 1 and 31"));
        }

        var bill = Bill.Create(
            tenantId,
            command.LedgerId,
            command.Name,
            command.Amount,
            command.DueDay,
            command.Frequency,
            command.Category,
            command.IsEssential,
            command.PaymentAccountId);

        await _billRepository.AddAsync(bill, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _ = Task.Run(async () =>
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var orchestrator = scope.ServiceProvider.GetRequiredService<IFinancialInsightsOrchestrator>();
                await orchestrator.RefreshAlertsForTenantAsync(tenantId, FinancialInsightsTrigger.CreateBill, null, CancellationToken.None);
            }
            catch
            {
                // Non-blocking fire-and-forget
            }
        });

        return Result.Success(bill.Id);
    }
}
