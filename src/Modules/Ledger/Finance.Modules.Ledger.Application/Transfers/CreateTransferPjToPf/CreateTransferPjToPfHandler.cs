using Finance.Common.Domain;
using Finance.Common.Infrastructure.Tenancy;
using Finance.Modules.Ledger.Application.Abstractions.Data;
using Finance.Modules.Ledger.Application.Categories;
using Finance.Modules.Ledger.Application.Transactions.CreateTransaction;
using Finance.Modules.Ledger.Domain;

namespace Finance.Modules.Ledger.Application.Transfers.CreateTransferPjToPf;

public sealed class CreateTransferPjToPfHandler : ICreateTransferPjToPfHandler
{
    private readonly ITransactionRepository _transactionRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly ICategorySeeder _categorySeeder;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentTenant _currentTenant;

    public CreateTransferPjToPfHandler(
        ITransactionRepository transactionRepository,
        ICategoryRepository categoryRepository,
        ICategorySeeder categorySeeder,
        IUnitOfWork unitOfWork,
        ICurrentTenant currentTenant)
    {
        _transactionRepository = transactionRepository;
        _categoryRepository = categoryRepository;
        _categorySeeder = categorySeeder;
        _unitOfWork = unitOfWork;
        _currentTenant = currentTenant;
    }

    public async Task<Result<Guid>> Handle(CreateTransferPjToPfCommand command, CancellationToken cancellationToken)
    {
        var tenantId = _currentTenant.GetRequiredTenantId();

        await _categorySeeder.EnsureSeededAsync(cancellationToken);

        var transferCategory = await _categoryRepository.FindByGroupNameAsync(
            tenantId,
            DefaultCategories.Transfers,
            command.TransferKind,
            cancellationToken);

        if (transferCategory is null)
        {
            return Result.Failure<Guid>(Error.NotFound("Category.NotFound", "Categoria de transferência não encontrada"));
        }

        var transferGroupId = Guid.NewGuid();

        var pjTransaction = Transaction.CreateTransfer(
            tenantId,
            command.PjAccountId,
            -command.Amount,
            $"Transferência: {command.Description}",
            command.OccurredAtUtc,
            transferGroupId,
            command.TransferKind,
            transferCategory.Id);

        var pfTransaction = Transaction.CreateTransfer(
            tenantId,
            command.PfAccountId,
            command.Amount,
            $"Transferência recebida: {command.Description}",
            command.OccurredAtUtc,
            transferGroupId,
            command.TransferKind,
            transferCategory.Id);

        await _transactionRepository.AddAsync(pjTransaction, cancellationToken);
        await _transactionRepository.AddAsync(pfTransaction, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(transferGroupId);
    }
}
