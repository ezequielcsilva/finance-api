using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Ledgers.Application.Abstractions.Data;
using Finance.Modules.Ledgers.Application.Accounts.CreateAccount;
using Finance.Modules.Ledgers.Application.Bills;
using Finance.Modules.Ledgers.Application.InstallmentPlans;
using Finance.Modules.Ledgers.Application.PlannedTransactions;
using Finance.Modules.Ledgers.Application.Transactions.CreateTransaction;
using Finance.Modules.Ledgers.Application.TransferPlans;
using Finance.Modules.Ledgers.Application.Goals;
using Finance.Modules.Ledgers.Domain;
using Finance.Modules.Ledgers.Domain.Bills;
using MediatR;

namespace Finance.Modules.Ledgers.Application.PlannedTransactions.ExecutePlannedTransaction;

public sealed class ExecutePlannedTransactionHandler : ICommandHandler<ExecutePlannedTransactionCommand, Guid>
{
    private readonly IPlannedTransactionRepository _plannedTransactionRepository;
    private readonly IBillRepository _billRepository;
    private readonly IBillPaymentRepository _billPaymentRepository;
    private readonly IInstallmentPlanRepository _installmentPlanRepository;
    private readonly ITransferPlanRepository _transferPlanRepository;
    private readonly IGoalRepository _goalRepository;
    private readonly IAccountRepository _accountRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentTenant _currentTenant;
    private readonly ISender _sender;

    public ExecutePlannedTransactionHandler(
        IPlannedTransactionRepository plannedTransactionRepository,
        IBillRepository billRepository,
        IBillPaymentRepository billPaymentRepository,
        IInstallmentPlanRepository installmentPlanRepository,
        ITransferPlanRepository transferPlanRepository,
        IGoalRepository goalRepository,
        IAccountRepository accountRepository,
        IUnitOfWork unitOfWork,
        ICurrentTenant currentTenant,
        ISender sender)
    {
        _plannedTransactionRepository = plannedTransactionRepository;
        _billRepository = billRepository;
        _billPaymentRepository = billPaymentRepository;
        _installmentPlanRepository = installmentPlanRepository;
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

        ExecutionData? executionData = await ResolveExecutionDataAsync(planned, tenantId, cancellationToken);
        if (executionData is null)
        {
            return Result.Failure<Guid>(Error.Failure("PlannedTransaction.NoAccount", "Could not resolve target account for planned transaction"));
        }

        DateTime occurredAt = planned.PlannedDate.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);

        Result<Guid> createResult = await _sender.Send(
            new CreateTransactionCommand(
                executionData.AccountId,
                planned.Amount,
                executionData.Description,
                occurredAt,
                CategoryId: executionData.CategoryId,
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

    private async Task<ExecutionData?> ResolveExecutionDataAsync(PlannedTransaction planned, Guid tenantId, CancellationToken cancellationToken)
    {
        return planned.SourceType switch
        {
            PlannedTransactionSourceType.Bill => await ResolveBillExecutionDataAsync(planned, tenantId, cancellationToken),
            PlannedTransactionSourceType.BillPayment => await ResolveBillPaymentExecutionDataAsync(planned, tenantId, cancellationToken),
            PlannedTransactionSourceType.TransferPlan => await ResolveTransferPlanExecutionDataAsync(planned, tenantId, cancellationToken),
            PlannedTransactionSourceType.Goal => await ResolveGoalExecutionDataAsync(planned, tenantId, cancellationToken),
            PlannedTransactionSourceType.InstallmentPlan => await ResolveInstallmentExecutionDataAsync(planned, tenantId, cancellationToken),
            _ => null
        };
    }

    private async Task<ExecutionData?> ResolveBillExecutionDataAsync(PlannedTransaction planned, Guid tenantId, CancellationToken cancellationToken)
    {
        if (planned.SourceId is null)
        {
            return null;
        }

        Bill? bill = await _billRepository.FindByIdAsync(tenantId, planned.SourceId.Value, cancellationToken);
        if (bill is null)
        {
            return null;
        }

        string description = $"Execução planejado {planned.SourceType} - {planned.Id:N}";
        return new ExecutionData(bill.PaymentAccountId, null, description);
    }

    private async Task<ExecutionData?> ResolveBillPaymentExecutionDataAsync(PlannedTransaction planned, Guid tenantId, CancellationToken cancellationToken)
    {
        if (planned.SourceId is null)
        {
            return null;
        }

        BillPayment? billPayment = await _billPaymentRepository.FindByIdAsync(tenantId, planned.SourceId.Value, cancellationToken);
        if (billPayment is null)
        {
            return null;
        }

        Bill? bill = await _billRepository.FindByIdAsync(tenantId, billPayment.BillId, cancellationToken);
        string description = bill is not null ? $"Pagamento: {bill.Name}" : $"Execução BillPayment - {planned.Id:N}";
        return new ExecutionData(billPayment.AccountId, billPayment.CategoryId, description);
    }

    private async Task<ExecutionData?> ResolveTransferPlanExecutionDataAsync(PlannedTransaction planned, Guid tenantId, CancellationToken cancellationToken)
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
        if (account is null)
        {
            return null;
        }

        string description = $"Execução planejado {planned.SourceType} - {planned.Id:N}";
        return new ExecutionData(account.Id, null, description);
    }

    private async Task<ExecutionData?> ResolveGoalExecutionDataAsync(PlannedTransaction planned, Guid tenantId, CancellationToken cancellationToken)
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
            if (account is null)
            {
                return null;
            }

            string description = $"Execução planejado {planned.SourceType} - {planned.Id:N}";
            return new ExecutionData(account.Id, null, description);
        }

        Account? firstAccount = await _accountRepository.GetFirstByLedgerAsync(tenantId, goal.LedgerId, cancellationToken);
        if (firstAccount is null)
        {
            return null;
        }

        string fallbackDescription = $"Execução planejado {planned.SourceType} - {planned.Id:N}";
        return new ExecutionData(firstAccount.Id, null, fallbackDescription);
    }

    private async Task<ExecutionData?> ResolveInstallmentExecutionDataAsync(PlannedTransaction planned, Guid tenantId, CancellationToken cancellationToken)
    {
        if (planned.SourceId is null)
        {
            return null;
        }

        InstallmentPlan? installmentPlan = await _installmentPlanRepository.FindByIdAsync(tenantId, planned.SourceId.Value, cancellationToken);
        if (installmentPlan is null)
        {
            return null;
        }

        int installmentNumber = installmentPlan.GetInstallmentNumberForMonth(planned.PlannedDate.Year, planned.PlannedDate.Month);
        string installmentPrefix = installmentPlan.Kind == InstallmentPlanKind.DebtFinancing
            ? "Financiamento"
            : "Parcela";
        string description = $"{installmentPrefix} {installmentNumber}/{installmentPlan.InstallmentCount} - {installmentPlan.Description}";
        return new ExecutionData(installmentPlan.AccountId, installmentPlan.CategoryId, description);
    }

    private sealed record ExecutionData(Guid AccountId, Guid? CategoryId, string Description);
}
