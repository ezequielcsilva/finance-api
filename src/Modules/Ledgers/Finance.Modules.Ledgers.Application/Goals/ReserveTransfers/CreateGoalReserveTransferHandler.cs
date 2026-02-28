using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Ledgers.Application.Abstractions.Data;
using Finance.Modules.Ledgers.Application.Accounts.CreateAccount;
using Finance.Modules.Ledgers.Application.Goals;
using Finance.Modules.Ledgers.Application.Transactions.CreateTransaction;
using Finance.Modules.Ledgers.Domain;
using Finance.Modules.Ledgers.Domain.Goals;

namespace Finance.Modules.Ledgers.Application.Goals.ReserveTransfers;

public sealed class CreateGoalReserveTransferHandler : ICommandHandler<CreateGoalReserveTransferCommand, CreateGoalReserveTransferResponse>
{
    private readonly IGoalRepository _goalRepository;
    private readonly IAccountRepository _accountRepository;
    private readonly ITransactionRepository _transactionRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentTenant _currentTenant;
    private readonly ICurrentUser _currentUser;

    public CreateGoalReserveTransferHandler(
        IGoalRepository goalRepository,
        IAccountRepository accountRepository,
        ITransactionRepository transactionRepository,
        IUnitOfWork unitOfWork,
        ICurrentTenant currentTenant,
        ICurrentUser currentUser)
    {
        _goalRepository = goalRepository;
        _accountRepository = accountRepository;
        _transactionRepository = transactionRepository;
        _unitOfWork = unitOfWork;
        _currentTenant = currentTenant;
        _currentUser = currentUser;
    }

    public async Task<Result<CreateGoalReserveTransferResponse>> Handle(
        CreateGoalReserveTransferCommand request,
        CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();

        if (request.Amount <= 0)
        {
            return Result.Failure<CreateGoalReserveTransferResponse>(
                Error.Validation("GoalReserveTransfer.InvalidAmount", "Amount must be greater than zero."));
        }

        Goal? goal = await _goalRepository.FindByIdAsync(tenantId, request.GoalId, cancellationToken).ConfigureAwait(false);
        if (goal is null)
        {
            return Result.Failure<CreateGoalReserveTransferResponse>(Error.NotFound("Goal.NotFound", "Goal not found"));
        }

        if (!goal.ReserveAccountId.HasValue)
        {
            return Result.Failure<CreateGoalReserveTransferResponse>(Error.Validation(
                "GoalReserveTransfer.NoReserveAccount",
                "Meta precisa de uma conta reserva configurada. Edite a meta e selecione uma conta."));
        }

        Guid reserveAccountId = goal.ReserveAccountId.Value;
        if (request.FromAccountId == reserveAccountId)
        {
            return Result.Failure<CreateGoalReserveTransferResponse>(Error.Validation(
                "GoalReserveTransfer.SameAccount",
                "Conta de origem não pode ser igual à conta reserva da meta."));
        }

        Account? fromAccount = await _accountRepository.FindByIdAsync(tenantId, request.FromAccountId, cancellationToken).ConfigureAwait(false);
        if (fromAccount is null || fromAccount.LedgerId != goal.LedgerId)
        {
            return Result.Failure<CreateGoalReserveTransferResponse>(Error.NotFound(
                "Account.NotFound",
                "Account not found or does not belong to the goal's ledger."));
        }

        if (fromAccount.AccountType != AccountType.Checking)
        {
            return Result.Failure<CreateGoalReserveTransferResponse>(Error.Validation(
                "GoalReserveTransfer.InvalidAccountType",
                "Conta de origem deve ser conta corrente (não cartão)."));
        }

        Account? reserveAccount = await _accountRepository.FindByIdAsync(tenantId, reserveAccountId, cancellationToken).ConfigureAwait(false);
        if (reserveAccount is null || reserveAccount.LedgerId != goal.LedgerId)
        {
            return Result.Failure<CreateGoalReserveTransferResponse>(Error.NotFound(
                "Account.NotFound",
                "Reserve account not found or does not belong to the goal's ledger."));
        }

        string description = string.IsNullOrWhiteSpace(request.Description) ? $"Aporte meta: {goal.Name}" : request.Description;
        var transferGroupId = Guid.NewGuid();
        Guid actorUserId = _currentUser.UserId;

        var debitTransaction = Transaction.CreateTransfer(
            tenantId,
            request.FromAccountId,
            -request.Amount,
            description,
            request.OccurredAtUtc,
            transferGroupId,
            TransferKind.GoalReserve,
            categoryId: null,
            actorUserId);

        var creditTransaction = Transaction.CreateTransfer(
            tenantId,
            reserveAccountId,
            request.Amount,
            description,
            request.OccurredAtUtc,
            transferGroupId,
            TransferKind.GoalReserve,
            categoryId: null,
            actorUserId);

        await _transactionRepository.AddAsync(debitTransaction, cancellationToken).ConfigureAwait(false);
        await _transactionRepository.AddAsync(creditTransaction, cancellationToken).ConfigureAwait(false);
        await _unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        return Result.Success(new CreateGoalReserveTransferResponse(
            transferGroupId,
            debitTransaction.Id,
            creditTransaction.Id));
    }
}
