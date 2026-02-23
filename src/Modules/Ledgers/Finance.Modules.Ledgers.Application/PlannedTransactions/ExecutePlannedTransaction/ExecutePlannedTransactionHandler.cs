using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Ledgers.Application.Abstractions.Data;
using Finance.Modules.Ledgers.Application.Accounts.CreateAccount;
using Finance.Modules.Ledgers.Application.Bills;
using Finance.Modules.Ledgers.Application.PlannedTransactions;
using Finance.Modules.Ledgers.Application.Transactions.CreateTransaction;
using Finance.Modules.Ledgers.Application.TransferPlans;
using Finance.Modules.Ledgers.Application.Goals;
using Finance.Modules.Ledgers.Domain;
using MediatR;

namespace Finance.Modules.Ledgers.Application.PlannedTransactions.ExecutePlannedTransaction;

public sealed class ExecutePlannedTransactionHandler : ICommandHandler<ExecutePlannedTransactionCommand, Guid>
{
    private readonly IPlannedTransactionRepository _plannedTransactionRepository;
    private readonly IBillRepository _billRepository;
    private readonly ITransferPlanRepository _transferPlanRepository;
    private readonly IGoalRepository _goalRepository;
    private readonly IAccountRepository _accountRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentTenant _currentTenant;
    private readonly ISender _sender;

    public ExecutePlannedTransactionHandler(
        IPlannedTransactionRepository plannedTransactionRepository,
        IBillRepository billRepository,
        ITransferPlanRepository transferPlanRepository,
        IGoalRepository goalRepository,
        IAccountRepository accountRepository,
        IUnitOfWork unitOfWork,
        ICurrentTenant currentTenant,
        ISender sender)
    {
        _plannedTransactionRepository = plannedTransactionRepository;
        _billRepository = billRepository;
        _transferPlanRepository = transferPlanRepository;
        _goalRepository = goalRepository;
        _accountRepository = accountRepository;
        _unitOfWork = unitOfWork;
        _currentTenant = currentTenant;
        _sender = sender;
    }

    public async Task<Result<Guid>> Handle(ExecutePlannedTransactionCommand request, CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();

        PlannedTransaction? planned = await _plannedTransactionRepository.FindByIdAsync(tenantId, request.PlannedTransactionId, cancellationToken);
        if (planned is null)
        {
            return Result.Failure<Guid>(Error.NotFound("PlannedTransaction.NotFound", "Planned transaction not found"));
        }

        if (planned.Status == PlannedTransactionStatus.Posted)
        {
            return Result.Success(planned.LinkedTransactionId!.Value);
        }

        if (planned.Status == PlannedTransactionStatus.Skipped)
        {
            return Result.Failure<Guid>(Error.Validation("PlannedTransaction.Skipped", "Cannot execute a skipped planned transaction"));
        }

        Guid? targetAccountId = await ResolveAccountAsync(planned, tenantId, cancellationToken);
        if (targetAccountId is null)
        {
            return Result.Failure<Guid>(Error.Failure("PlannedTransaction.NoAccount", "Could not resolve target account for planned transaction"));
        }

        DateTime occurredAt = planned.PlannedDate.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        string description = $"Execução planejado {planned.SourceType} - {planned.Id:N}";

        Result<Guid> createResult = await _sender.Send(
            new CreateTransactionCommand(
                targetAccountId.Value,
                planned.Amount,
                description,
                occurredAt,
                CategoryId: null,
                CostCenterId: null,
                Tags: null),
            cancellationToken);

        if (createResult.IsFailure)
        {
            return Result.Failure<Guid>(createResult.Error);
        }

        planned.MarkAsPosted(createResult.Value);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success(createResult.Value);
    }

    private async Task<Guid?> ResolveAccountAsync(PlannedTransaction planned, Guid tenantId, CancellationToken cancellationToken)
    {
        return planned.SourceType switch
        {
            PlannedTransactionSourceType.Bill => await ResolveBillAccountAsync(planned, tenantId, cancellationToken),
            PlannedTransactionSourceType.TransferPlan => await ResolveTransferPlanAccountAsync(planned, tenantId, cancellationToken),
            PlannedTransactionSourceType.Goal => await ResolveGoalAccountAsync(planned, tenantId, cancellationToken),
            _ => null
        };
    }

    private async Task<Guid?> ResolveBillAccountAsync(PlannedTransaction planned, Guid tenantId, CancellationToken cancellationToken)
    {
        if (planned.SourceId is null)
        {
            return null;
        }

        Bill? bill = await _billRepository.FindByIdAsync(tenantId, planned.SourceId.Value, cancellationToken);
        return bill?.PaymentAccountId;
    }

    private async Task<Guid?> ResolveTransferPlanAccountAsync(PlannedTransaction planned, Guid tenantId, CancellationToken cancellationToken)
    {
        if (planned.SourceId is null)
        {
            return null;
        }

        TransferPlan? plan = await _transferPlanRepository.FindByIdAsync(tenantId, planned.SourceId.Value, cancellationToken);
        if (plan is null)
        {
            return null;
        }

        Account? account = await _accountRepository.GetFirstByLedgerAsync(tenantId, planned.LedgerId, cancellationToken);
        return account?.Id;
    }

    private async Task<Guid?> ResolveGoalAccountAsync(PlannedTransaction planned, Guid tenantId, CancellationToken cancellationToken)
    {
        if (planned.SourceId is null)
        {
            return null;
        }

        Goal? goal = await _goalRepository.FindByIdAsync(tenantId, planned.SourceId.Value, cancellationToken);
        if (goal is null)
        {
            return null;
        }

        if (goal.ReserveAccountId.HasValue)
        {
            Account? account = await _accountRepository.FindByIdAsync(tenantId, goal.ReserveAccountId.Value, cancellationToken);
            return account?.Id;
        }

        Account? firstAccount = await _accountRepository.GetFirstByLedgerAsync(tenantId, goal.LedgerId, cancellationToken);
        return firstAccount?.Id;
    }
}
