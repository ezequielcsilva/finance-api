using Finance.Common.Domain;
using Finance.Common.Infrastructure.Tenancy;
using Finance.Modules.Ledger.Application.Abstractions.Data;
using Finance.Modules.Ledger.Application.Categories;
using Finance.Modules.Ledger.Application.FinancialInsights;
using Finance.Modules.Ledger.Domain;
using Microsoft.Extensions.DependencyInjection;

namespace Finance.Modules.Ledger.Application.Transactions.CreateTransaction;

public sealed class CreateTransactionHandler : ICreateTransactionHandler
{
    private readonly ITransactionRepository _transactionRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentTenant _currentTenant;
    private readonly IServiceScopeFactory _scopeFactory;

    public CreateTransactionHandler(
        ITransactionRepository transactionRepository,
        ICategoryRepository categoryRepository,
        IUnitOfWork unitOfWork,
        ICurrentTenant currentTenant,
        IServiceScopeFactory scopeFactory)
    {
        _transactionRepository = transactionRepository;
        _categoryRepository = categoryRepository;
        _unitOfWork = unitOfWork;
        _currentTenant = currentTenant;
        _scopeFactory = scopeFactory;
    }

    public async Task<Result<Guid>> Handle(CreateTransactionCommand command, CancellationToken cancellationToken)
    {
        var tenantId = _currentTenant.GetRequiredTenantId();

        if (command.CategoryId.HasValue)
        {
            var category = await _categoryRepository.FindByIdAsync(tenantId, command.CategoryId.Value, cancellationToken);
            if (category is null)
            {
                return Result.Failure<Guid>(new Error("Category.NotFound", "Category not found", ErrorType.NotFound));
            }
            if (category.IsArchived)
            {
                return Result.Failure<Guid>(new Error("Category.Archived", "Cannot assign an archived category to a transaction", ErrorType.Validation));
            }
        }

        var transaction = Transaction.Create(
            tenantId,
            command.AccountId,
            command.Amount,
            command.Description,
            command.OccurredAtUtc,
            command.CategoryId);

        await _transactionRepository.AddAsync(transaction, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _ = Task.Run(async () =>
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var orchestrator = scope.ServiceProvider.GetRequiredService<IFinancialInsightsOrchestrator>();
                await orchestrator.RefreshAlertsForTenantAsync(
                    tenantId,
                    FinancialInsightsTrigger.CreateTransaction,
                    command.Amount,
                    CancellationToken.None);
            }
            catch
            {
                // Non-blocking fire-and-forget
            }
        });

        return Result.Success(transaction.Id);
    }
}
