using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Cash.Application.Abstractions.Data;
using Finance.Modules.Cash.Domain.Accounts;
using Finance.Modules.Cash.Domain.Ledgers;
using Finance.Modules.Cash.Domain.Transactions;

namespace Finance.Modules.Cash.Application.Transfers.CreateTransferPjToPf;

public sealed class CreateTransferPjToPfHandler : ICommandHandler<CreateTransferPjToPfCommand, Guid>
{
    private readonly ITransactionRepository _transactionRepository;
    private readonly IAccountRepository _accountRepository;
    private readonly ILedgerRepository _ledgerRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentTenant _currentTenant;

    public CreateTransferPjToPfHandler(
        ITransactionRepository transactionRepository,
        IAccountRepository accountRepository,
        ILedgerRepository ledgerRepository,
        IUnitOfWork unitOfWork,
        ICurrentTenant currentTenant)
    {
        _transactionRepository = transactionRepository;
        _accountRepository = accountRepository;
        _ledgerRepository = ledgerRepository;
        _unitOfWork = unitOfWork;
        _currentTenant = currentTenant;
    }

    public async Task<Result<Guid>> Handle(CreateTransferPjToPfCommand request, CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();

        Account? pjAccount = await _accountRepository.FindByIdAsync(tenantId, request.PjAccountId, cancellationToken);
        if (pjAccount is null)
        {
            return Result.Failure<Guid>(Error.NotFound("Account.NotFound", "PJ account not found"));
        }

        Account? pfAccount = await _accountRepository.FindByIdAsync(tenantId, request.PfAccountId, cancellationToken);
        if (pfAccount is null)
        {
            return Result.Failure<Guid>(Error.NotFound("Account.NotFound", "PF account not found"));
        }

        Ledger? pjLedger = await _ledgerRepository.FindByIdAsync(tenantId, pjAccount.LedgerId, cancellationToken);
        if (pjLedger is null || pjLedger.Type != LedgerType.Business)
        {
            return Result.Failure<Guid>(Error.Validation("TransferPjToPf.PjMustBeBusiness", "PJ account must belong to a Business ledger"));
        }

        Ledger? pfLedger = await _ledgerRepository.FindByIdAsync(tenantId, pfAccount.LedgerId, cancellationToken);
        if (pfLedger is null || pfLedger.Type != LedgerType.Personal)
        {
            return Result.Failure<Guid>(Error.Validation("TransferPjToPf.PfMustBePersonal", "PF account must belong to a Personal ledger"));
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
            request.CategoryId);

        var pfTransaction = Transaction.CreateTransfer(
            tenantId,
            request.PfAccountId,
            request.Amount,
            $"Transferência recebida: {request.Description}",
            request.OccurredAtUtc,
            transferGroupId,
            request.TransferKind,
            request.CategoryId);

        await _transactionRepository.AddAsync(pjTransaction, cancellationToken);
        await _transactionRepository.AddAsync(pfTransaction, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(transferGroupId);
    }
}
