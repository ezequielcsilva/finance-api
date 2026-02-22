using Finance.Common.Application.EventLog;
using Finance.Common.Application.Messaging;
using Finance.Common.Domain;
using Finance.Common.Application.Tenancy;
using Finance.Modules.Ledgers.Application.Abstractions.Data;
using Finance.Modules.Ledgers.Application.Categories;
using Finance.Modules.Ledgers.Application.Transactions.CreateTransaction;
using Finance.Modules.Ledgers.Domain;

namespace Finance.Modules.Ledgers.Application.Transfers.CreateTransferPjToPf;

public sealed class CreateTransferPjToPfHandler : ICommandHandler<CreateTransferPjToPfCommand, Guid>
{
    private readonly ITransactionRepository _transactionRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly ICategorySeeder _categorySeeder;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentTenant _currentTenant;
    private readonly ICurrentUser _currentUser;
    private readonly IEventLogWriter _eventLogWriter;

    public CreateTransferPjToPfHandler(
        ITransactionRepository transactionRepository,
        ICategoryRepository categoryRepository,
        ICategorySeeder categorySeeder,
        IUnitOfWork unitOfWork,
        ICurrentTenant currentTenant,
        ICurrentUser currentUser,
        IEventLogWriter eventLogWriter)
    {
        _transactionRepository = transactionRepository;
        _categoryRepository = categoryRepository;
        _categorySeeder = categorySeeder;
        _unitOfWork = unitOfWork;
        _currentTenant = currentTenant;
        _currentUser = currentUser;
        _eventLogWriter = eventLogWriter;
    }

    public async Task<Result<Guid>> Handle(CreateTransferPjToPfCommand request, CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();

        await _categorySeeder.EnsureSeededAsync(cancellationToken);

        Category? transferCategory = await _categoryRepository.FindByGroupNameAsync(
            tenantId,
            DefaultCategories.Transfers,
            request.TransferKind,
            cancellationToken);

        if (transferCategory is null)
        {
            return Result.Failure<Guid>(Error.NotFound("Category.NotFound", "Categoria de transferência não encontrada"));
        }

        var transferGroupId = Guid.NewGuid();

        var pjTransaction = Transaction.CreateTransfer(
            tenantId,
            request.PjAccountId,
            -request.Amount,
            $"Transferência: {request.Description}",
            request.OccurredAtUtc,
            transferGroupId,
            request.TransferKind,
            transferCategory.Id);

        var pfTransaction = Transaction.CreateTransfer(
            tenantId,
            request.PfAccountId,
            request.Amount,
            $"Transferência recebida: {request.Description}",
            request.OccurredAtUtc,
            transferGroupId,
            request.TransferKind,
            transferCategory.Id);

        await _transactionRepository.AddAsync(pjTransaction, cancellationToken);
        await _transactionRepository.AddAsync(pfTransaction, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _eventLogWriter.AppendAsync(new EventLogEntry
        {
            TenantId = tenantId,
            OccurredAtUtc = DateTimeOffset.UtcNow,
            EventType = "ledger.transfer.created",
            AggregateType = "Transfer",
            AggregateId = transferGroupId,
            ActorUserId = _currentUser.UserId.ToString(),
            Severity = "Info",
            Data = new
            {
                transferGroupId,
                pjAccountId = request.PjAccountId,
                pfAccountId = request.PfAccountId,
                amount = request.Amount,
                occurredAtUtc = request.OccurredAtUtc,
                kind = request.TransferKind
            }
        }, cancellationToken);

        return Result.Success(transferGroupId);
    }
}
