using Finance.Common.Application.EventLog;
using Finance.Common.Application.Messaging;
using Finance.Common.Domain;
using Finance.Common.Application.Tenancy;
using Finance.Modules.Ledgers.Application.Abstractions.Data;
using Finance.Modules.Ledgers.Application.Categories;
using Finance.Modules.Ledgers.Application.FinancialInsights;
using Finance.Modules.Ledgers.Domain;
using Microsoft.Extensions.DependencyInjection;

namespace Finance.Modules.Ledgers.Application.Transactions.CreateTransaction;

public sealed class CreateTransactionHandler : ICommandHandler<CreateTransactionCommand, Guid>
{
    private readonly ITransactionRepository _transactionRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentTenant _currentTenant;
    private readonly ICurrentUser _currentUser;
    private readonly IEventLogWriter _eventLogWriter;
    private readonly IServiceScopeFactory _scopeFactory;

    public CreateTransactionHandler(
        ITransactionRepository transactionRepository,
        ICategoryRepository categoryRepository,
        IUnitOfWork unitOfWork,
        ICurrentTenant currentTenant,
        ICurrentUser currentUser,
        IEventLogWriter eventLogWriter,
        IServiceScopeFactory scopeFactory)
    {
        _transactionRepository = transactionRepository;
        _categoryRepository = categoryRepository;
        _unitOfWork = unitOfWork;
        _currentTenant = currentTenant;
        _currentUser = currentUser;
        _eventLogWriter = eventLogWriter;
        _scopeFactory = scopeFactory;
    }

    public async Task<Result<Guid>> Handle(CreateTransactionCommand request, CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();

        if (request.CategoryId.HasValue)
        {
            Category? category = await _categoryRepository.FindByIdAsync(tenantId, request.CategoryId.Value, cancellationToken);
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
            request.AccountId,
            request.Amount,
            request.Description,
            request.OccurredAtUtc,
            request.CategoryId);

        await _transactionRepository.AddAsync(transaction, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _eventLogWriter.AppendAsync(new EventLogEntry
        {
            TenantId = tenantId,
            OccurredAtUtc = DateTimeOffset.UtcNow,
            EventType = "ledger.transaction.created",
            AggregateType = "Transaction",
            AggregateId = transaction.Id,
            ActorUserId = _currentUser.UserId.ToString(),
            Severity = "Info",
            Data = new
            {
                transactionId = transaction.Id,
                accountId = request.AccountId,
                amount = request.Amount,
                occurredAtUtc = request.OccurredAtUtc,
                categoryId = request.CategoryId
            }
        }, cancellationToken);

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
                    CancellationToken.None);
            }
            catch
            {
                // Non-blocking fire-and-forget
            }
        }, CancellationToken.None);

        return Result.Success(transaction.Id);
    }
}
