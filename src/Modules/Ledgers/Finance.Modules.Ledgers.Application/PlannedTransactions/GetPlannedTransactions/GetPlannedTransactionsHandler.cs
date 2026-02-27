using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Ledgers.Application.Bills;
using Finance.Modules.Ledgers.Application.Goals;
using Finance.Modules.Ledgers.Application.InstallmentPlans;
using Finance.Modules.Ledgers.Application.PlannedTransactions;
using Finance.Modules.Ledgers.Application.Transactions.CreateTransaction;
using Finance.Modules.Ledgers.Application.TransferPlans;
using Finance.Modules.Ledgers.Domain;

namespace Finance.Modules.Ledgers.Application.PlannedTransactions.GetPlannedTransactions;

public sealed class GetPlannedTransactionsHandler : IQueryHandler<GetPlannedTransactionsQuery, IReadOnlyList<PlannedTransactionResponse>>
{
    private readonly IPlannedTransactionRepository _plannedTransactionRepository;
    private readonly ITransactionRepository _transactionRepository;
    private readonly IInstallmentPlanRepository _installmentPlanRepository;
    private readonly IBillRepository _billRepository;
    private readonly ITransferPlanRepository _transferPlanRepository;
    private readonly IGoalRepository _goalRepository;
    private readonly ICurrentTenant _currentTenant;

    public GetPlannedTransactionsHandler(
        IPlannedTransactionRepository plannedTransactionRepository,
        ITransactionRepository transactionRepository,
        IInstallmentPlanRepository installmentPlanRepository,
        IBillRepository billRepository,
        ITransferPlanRepository transferPlanRepository,
        IGoalRepository goalRepository,
        ICurrentTenant currentTenant)
    {
        _plannedTransactionRepository = plannedTransactionRepository;
        _transactionRepository = transactionRepository;
        _installmentPlanRepository = installmentPlanRepository;
        _billRepository = billRepository;
        _transferPlanRepository = transferPlanRepository;
        _goalRepository = goalRepository;
        _currentTenant = currentTenant;
    }

    public async Task<Result<IReadOnlyList<PlannedTransactionResponse>>> Handle(GetPlannedTransactionsQuery request, CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();

        IReadOnlyList<PlannedTransaction> planned = await _plannedTransactionRepository.GetByTenantLedgerYearMonthAsync(
            tenantId,
            request.LedgerId,
            request.Year,
            request.Month,
            cancellationToken);

        Guid[] linkedIds = planned
            .Where(p => p.LinkedTransactionId.HasValue)
            .Select(p => p.LinkedTransactionId!.Value)
            .Distinct()
            .ToArray();

        IReadOnlyDictionary<Guid, LinkedTransactionInfo> linkedInfo = await _transactionRepository.GetLinkedInfoByIdsAsync(
            tenantId,
            linkedIds,
            cancellationToken);

        IReadOnlyDictionary<Guid, SourceDescriptionData> sourceDescriptions = await LoadSourceDescriptionsAsync(tenantId, planned, cancellationToken);

        var response = planned
            .Select(p => BuildResponse(p, linkedInfo, sourceDescriptions))
            .ToList();

        return Result.Success<IReadOnlyList<PlannedTransactionResponse>>(response);
    }

    private async Task<IReadOnlyDictionary<Guid, SourceDescriptionData>> LoadSourceDescriptionsAsync(
        Guid tenantId,
        IReadOnlyList<PlannedTransaction> planned,
        CancellationToken cancellationToken)
    {
        var installmentIds = planned
            .Where(p => p.SourceId.HasValue && p.SourceType == PlannedTransactionSourceType.InstallmentPlan)
            .Select(p => p.SourceId!.Value)
            .Distinct()
            .ToArray();

        var billIds = planned
            .Where(p => p.SourceId.HasValue && p.SourceType == PlannedTransactionSourceType.Bill)
            .Select(p => p.SourceId!.Value)
            .Distinct()
            .ToArray();

        var transferIds = planned
            .Where(p => p.SourceId.HasValue && p.SourceType == PlannedTransactionSourceType.TransferPlan)
            .Select(p => p.SourceId!.Value)
            .Distinct()
            .ToArray();

        var goalIds = planned
            .Where(p => p.SourceId.HasValue && p.SourceType == PlannedTransactionSourceType.Goal)
            .Select(p => p.SourceId!.Value)
            .Distinct()
            .ToArray();

        // Carregamento sequencial para evitar concorrência no DbContext (não é thread-safe)
        var result = new Dictionary<Guid, SourceDescriptionData>();
        foreach (Guid id in installmentIds)
        {
            InstallmentPlan? plan = await _installmentPlanRepository.FindByIdAsync(tenantId, id, cancellationToken);
            if (plan is not null)
            {
                result[plan.Id] = new SourceDescriptionData(PlannedTransactionSourceType.InstallmentPlan, plan, null, null, null);
            }
        }
        foreach (Guid id in billIds)
        {
            Bill? bill = await _billRepository.FindByIdAsync(tenantId, id, cancellationToken);
            if (bill is not null)
            {
                result[bill.Id] = new SourceDescriptionData(PlannedTransactionSourceType.Bill, null, bill, null, null);
            }
        }
        foreach (Guid id in transferIds)
        {
            TransferPlan? transfer = await _transferPlanRepository.FindByIdAsync(tenantId, id, cancellationToken);
            if (transfer is not null)
            {
                result[transfer.Id] = new SourceDescriptionData(PlannedTransactionSourceType.TransferPlan, null, null, transfer, null);
            }
        }
        foreach (Guid id in goalIds)
        {
            Goal? goal = await _goalRepository.FindByIdAsync(tenantId, id, cancellationToken);
            if (goal is not null)
            {
                result[goal.Id] = new SourceDescriptionData(PlannedTransactionSourceType.Goal, null, null, null, goal);
            }
        }

        return result;
    }

    private static string ResolveDescription(PlannedTransaction p, IReadOnlyDictionary<Guid, SourceDescriptionData> sourceDescriptions)
    {
        if (!p.SourceId.HasValue || !sourceDescriptions.TryGetValue(p.SourceId.Value, out var data))
        {
            return $"{p.SourceType}";
        }

        return data.SourceType switch
        {
            PlannedTransactionSourceType.InstallmentPlan when data.InstallmentPlan is { } plan => BuildInstallmentPlanDescription(plan, p.PlannedDate),
            PlannedTransactionSourceType.Bill when data.Bill is { } bill => bill.Name,
            PlannedTransactionSourceType.TransferPlan when data.TransferPlan is { } transfer => $"Transferência dia {transfer.DayOfMonth}",
            PlannedTransactionSourceType.Goal when data.Goal is { } goal => goal.Name,
            _ => $"{p.SourceType}"
        };
    }

    private static string BuildInstallmentPlanDescription(InstallmentPlan plan, DateOnly plannedDate)
    {
        int installmentNumber = plan.GetInstallmentNumberForMonth(plannedDate.Year, plannedDate.Month);
        string prefix = plan.Kind == InstallmentPlanKind.DebtFinancing ? "Financiamento" : "Parcela";
        return $"{prefix} {installmentNumber}/{plan.InstallmentCount} - {plan.Description}";
    }

    private static PlannedTransactionResponse BuildResponse(
        PlannedTransaction p,
        IReadOnlyDictionary<Guid, LinkedTransactionInfo> linkedInfo,
        IReadOnlyDictionary<Guid, SourceDescriptionData> sourceDescriptions)
    {
        decimal? linkedAmount = null;
        DateOnly? linkedOccurredAt = null;
        decimal? amountVariance = null;
        int? dateVarianceDays = null;

        if (p.LinkedTransactionId.HasValue && linkedInfo.TryGetValue(p.LinkedTransactionId.Value, out LinkedTransactionInfo info))
        {
            linkedAmount = info.Amount;
            linkedOccurredAt = info.OccurredAt;
            amountVariance = info.Amount - p.Amount;
            dateVarianceDays = (info.OccurredAt.ToDateTime(TimeOnly.MinValue) - p.PlannedDate.ToDateTime(TimeOnly.MinValue)).Days;
        }

        string? description = ResolveDescription(p, sourceDescriptions);

        return new PlannedTransactionResponse(
            p.Id,
            p.LedgerId,
            p.Amount,
            p.PlannedDate,
            p.SourceType,
            p.SourceId,
            p.Status,
            description,
            p.LinkedTransactionId,
            linkedAmount,
            linkedOccurredAt,
            amountVariance,
            dateVarianceDays);
    }

    private sealed record SourceDescriptionData(
        string SourceType,
        InstallmentPlan? InstallmentPlan,
        Bill? Bill,
        TransferPlan? TransferPlan,
        Goal? Goal);
}
