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

    public CreateTransferPjToPfHandler(
        ITransactionRepository transactionRepository,
        ICategoryRepository categoryRepository,
        ICategorySeeder categorySeeder,
        IUnitOfWork unitOfWork,
        ICurrentTenant currentTenant,
        ICurrentUser currentUser)
    {
        _transactionRepository = transactionRepository;
        _categoryRepository = categoryRepository;
        _categorySeeder = categorySeeder;
        _unitOfWork = unitOfWork;
        _currentTenant = currentTenant;
        _currentUser = currentUser;
    }

    public async Task<Result<Guid>> Handle(CreateTransferPjToPfCommand request, CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();

        await _categorySeeder.EnsureSeededAsync(cancellationToken).ConfigureAwait(false);

        Category? transferCategory = await _categoryRepository.FindByGroupNameAsync(
            tenantId,
            DefaultCategories.Transfers,
            request.TransferKind,
            cancellationToken).ConfigureAwait(false);

        if (transferCategory is null)
        {
            return Result.Failure<Guid>(Error.NotFound("Category.NotFound", "Categoria de transferência não encontrada"));
        }

        var transferGroupId = Guid.NewGuid();

        Guid actorUserId = _currentUser.UserId;
        var pjTransaction = Transaction.CreateTransfer(
            tenantId,
            request.PjAccountId,
            -request.Amount,
            $"Transferência: {request.Description}",
            request.OccurredAtUtc,
            transferGroupId,
            request.TransferKind,
            transferCategory.Id,
            actorUserId);

        var pfTransaction = Transaction.CreateTransfer(
            tenantId,
            request.PfAccountId,
            request.Amount,
            $"Transferência recebida: {request.Description}",
            request.OccurredAtUtc,
            transferGroupId,
            request.TransferKind,
            transferCategory.Id,
            actorUserId);

        await _transactionRepository.AddAsync(pjTransaction, cancellationToken).ConfigureAwait(false);
        await _transactionRepository.AddAsync(pfTransaction, cancellationToken).ConfigureAwait(false);
        await _unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        return Result.Success(transferGroupId);
    }
}
