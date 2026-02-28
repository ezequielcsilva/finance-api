using Finance.Common.Application.Messaging;
using Finance.Common.Domain;
using Finance.Common.Application.Tenancy;
using Finance.Modules.Ledgers.Application.Abstractions.Data;
using Finance.Modules.Ledgers.Application.Accounts.CreateAccount;
using Finance.Modules.Ledgers.Application.Categories;
using Finance.Modules.Ledgers.Application.CostCenters;
using Finance.Modules.Ledgers.Application.LedgerPeriods;
using Finance.Modules.Ledgers.Application.FinancialInsights;
using Finance.Modules.Ledgers.Domain;
using Finance.Modules.Ledgers.Domain.CostCenters;
using Microsoft.Extensions.DependencyInjection;

namespace Finance.Modules.Ledgers.Application.Transactions.CreateTransaction;

public sealed class CreateTransactionHandler : ICommandHandler<CreateTransactionCommand, Guid>
{
    private readonly ITransactionRepository _transactionRepository;
    private readonly IAccountRepository _accountRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly ICostCenterRepository _costCenterRepository;
    private readonly ILedgerPeriodRepository _ledgerPeriodRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentTenant _currentTenant;
    private readonly ICurrentUser _currentUser;
    private readonly IServiceScopeFactory _scopeFactory;

    public CreateTransactionHandler(
        ITransactionRepository transactionRepository,
        IAccountRepository accountRepository,
        ICategoryRepository categoryRepository,
        ICostCenterRepository costCenterRepository,
        ILedgerPeriodRepository ledgerPeriodRepository,
        IUnitOfWork unitOfWork,
        ICurrentTenant currentTenant,
        ICurrentUser currentUser,
        IServiceScopeFactory scopeFactory)
    {
        _transactionRepository = transactionRepository;
        _accountRepository = accountRepository;
        _categoryRepository = categoryRepository;
        _costCenterRepository = costCenterRepository;
        _ledgerPeriodRepository = ledgerPeriodRepository;
        _unitOfWork = unitOfWork;
        _currentTenant = currentTenant;
        _currentUser = currentUser;
        _scopeFactory = scopeFactory;
    }

    public async Task<Result<Guid>> Handle(CreateTransactionCommand request, CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();

        Account? account = await _accountRepository.FindByIdAsync(tenantId, request.AccountId, cancellationToken).ConfigureAwait(false);
        if (account is null)
        {
            return Result.Failure<Guid>(Error.NotFound("Account.NotFound", "Account not found"));
        }

        bool periodClosed = await _ledgerPeriodRepository.IsPeriodClosedAsync(
            tenantId,
            account.LedgerId,
            request.OccurredAtUtc.Year,
            request.OccurredAtUtc.Month,
            cancellationToken).ConfigureAwait(false);
        if (periodClosed)
        {
            return Result.Failure<Guid>(new Error(
                "LedgerPeriod.Closed",
                "Cannot add transactions to a closed period. Reopen the period to make changes.",
                ErrorType.Conflict));
        }

        if (request.CategoryId.HasValue)
        {
            Category? category = await _categoryRepository.FindByIdAsync(tenantId, request.CategoryId.Value, cancellationToken).ConfigureAwait(false);
            if (category is null)
            {
                return Result.Failure<Guid>(new Error("Category.NotFound", "Category not found", ErrorType.NotFound));
            }
            if (category.IsArchived)
            {
                return Result.Failure<Guid>(new Error("Category.Archived", "Cannot assign an archived category to a transaction", ErrorType.Validation));
            }
        }

        if (request.CostCenterId.HasValue)
        {
            CostCenter? costCenter = await _costCenterRepository.FindByIdAsync(tenantId, request.CostCenterId.Value, cancellationToken).ConfigureAwait(false);
            if (costCenter is null)
            {
                return Result.Failure<Guid>(Error.NotFound("CostCenter.NotFound", "Cost center not found"));
            }
        }

        string? tags = string.IsNullOrWhiteSpace(request.Tags) ? null : request.Tags.Trim();
        if (tags?.Length > 200)
        {
            tags = tags[..200];
        }

        var transaction = Transaction.Create(
            tenantId,
            request.AccountId,
            request.Amount,
            request.Description,
            request.OccurredAtUtc,
            request.CategoryId,
            request.CostCenterId,
            tags,
            _currentUser.UserId);

        await _transactionRepository.AddAsync(transaction, cancellationToken).ConfigureAwait(false);
        await _unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        _ = Task.Run(async () =>
        {
            try
            {
                using IServiceScope scope = _scopeFactory.CreateScope();
                IFinancialInsightsOrchestrator orchestrator = scope.ServiceProvider.GetRequiredService<IFinancialInsightsOrchestrator>();
                await orchestrator.RefreshAlertsForTenantAsync(
                    tenantId,
                    FinancialInsightsTrigger.CreateTransaction,
                    request.Amount,
                    CancellationToken.None).ConfigureAwait(false);
            }
            catch
            {
                // Non-blocking fire-and-forget
            }
        }, CancellationToken.None);

        return Result.Success(transaction.Id);
    }
}
