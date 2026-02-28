using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Ledgers.Application.Accounts.CreateAccount;
using Finance.Modules.Ledgers.Application.Bills;
using Finance.Modules.Ledgers.Application.Categories;
using Finance.Modules.Ledgers.Application.Goals;
using Finance.Modules.Ledgers.Application.InstallmentPlans;
using Finance.Modules.Ledgers.Application.PlannedTransactions;
using Finance.Modules.Ledgers.Application.Transactions.CreateTransaction;
using Finance.Modules.Ledgers.Application.TransferPlans;
using Finance.Modules.Ledgers.Domain;
using Finance.Modules.Ledgers.Domain.Bills;
using Finance.Modules.Ledgers.Domain.Goals;

namespace Finance.Modules.Ledgers.Application.PlannedTransactions.GetPlannedTransactions;

public sealed class GetPlannedTransactionsHandler : IQueryHandler<GetPlannedTransactionsQuery, IReadOnlyList<PlannedTransactionResponse>>
{
    private readonly IPlannedTransactionRepository _plannedTransactionRepository;
    private readonly ITransactionRepository _transactionRepository;
    private readonly IInstallmentPlanRepository _installmentPlanRepository;
    private readonly IBillRepository _billRepository;
    private readonly IBillPaymentRepository _billPaymentRepository;
    private readonly ITransferPlanRepository _transferPlanRepository;
    private readonly IGoalRepository _goalRepository;
    private readonly IAccountRepository _accountRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly ICurrentTenant _currentTenant;

    public GetPlannedTransactionsHandler(
        IPlannedTransactionRepository plannedTransactionRepository,
        ITransactionRepository transactionRepository,
        IInstallmentPlanRepository installmentPlanRepository,
        IBillRepository billRepository,
        IBillPaymentRepository billPaymentRepository,
        ITransferPlanRepository transferPlanRepository,
        IGoalRepository goalRepository,
        IAccountRepository accountRepository,
        ICategoryRepository categoryRepository,
        ICurrentTenant currentTenant)
    {
        _plannedTransactionRepository = plannedTransactionRepository;
        _transactionRepository = transactionRepository;
        _installmentPlanRepository = installmentPlanRepository;
        _billRepository = billRepository;
        _billPaymentRepository = billPaymentRepository;
        _transferPlanRepository = transferPlanRepository;
        _goalRepository = goalRepository;
        _accountRepository = accountRepository;
        _categoryRepository = categoryRepository;
        _currentTenant = currentTenant;
    }

    public async Task<Result<IReadOnlyList<PlannedTransactionResponse>>> Handle(GetPlannedTransactionsQuery request, CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();

        DateOnly from = request.From ?? DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(-1));
        DateOnly to = request.To ?? DateOnly.FromDateTime(DateTime.UtcNow);

        if (from > to)
        {
            return Result.Failure<IReadOnlyList<PlannedTransactionResponse>>(
                Error.Validation("PlannedTransaction.InvalidRange", "From date must be before or equal to To date"));
        }

        const int maxRangeDays = 365;
        if ((to.ToDateTime(TimeOnly.MinValue) - from.ToDateTime(TimeOnly.MinValue)).TotalDays > maxRangeDays)
        {
            return Result.Failure<IReadOnlyList<PlannedTransactionResponse>>(
                Error.Validation("PlannedTransaction.RangeTooLarge", $"Date range cannot exceed {maxRangeDays} days"));
        }

        IReadOnlyList<PlannedTransaction> planned = await _plannedTransactionRepository.GetByTenantLedgerDateRangeAsync(
            tenantId,
            request.LedgerId,
            from,
            to,
            cancellationToken).ConfigureAwait(false);

        Guid[] linkedIds = planned
            .Where(p => p.LinkedTransactionId.HasValue)
            .Select(p => p.LinkedTransactionId!.Value)
            .Distinct()
            .ToArray();

        IReadOnlyDictionary<Guid, LinkedTransactionInfo> linkedInfo = await _transactionRepository.GetLinkedInfoByIdsAsync(
            tenantId,
            linkedIds,
            cancellationToken).ConfigureAwait(false);

        IReadOnlyDictionary<Guid, SourceDescriptionData> sourceDescriptions = await LoadSourceDescriptionsAsync(tenantId, planned, cancellationToken).ConfigureAwait(false);

        IReadOnlyDictionary<Guid, (Guid? AccountId, Guid? CategoryId)> accountCategoryByPlanned = await ResolveAccountAndCategoryAsync(
            tenantId, planned, sourceDescriptions, cancellationToken).ConfigureAwait(false);

        var accountIds = accountCategoryByPlanned.Values
            .Select(x => x.AccountId)
            .Where(id => id.HasValue)
            .Select(id => id!.Value)
            .Distinct()
            .ToArray();

        var categoryIds = accountCategoryByPlanned.Values
            .Select(x => x.CategoryId)
            .Where(id => id.HasValue)
            .Select(id => id!.Value)
            .Distinct()
            .ToArray();

        var accountNames = new Dictionary<Guid, string>();
        var categoryNames = new Dictionary<Guid, string>();
        foreach (Guid id in accountIds)
        {
            Account? acc = await _accountRepository.FindByIdAsync(tenantId, id, cancellationToken).ConfigureAwait(false);
            if (acc is not null)
            {
                accountNames[id] = acc.Name;
            }
        }
        foreach (Guid id in categoryIds)
        {
            Category? cat = await _categoryRepository.FindByIdAsync(tenantId, id, cancellationToken).ConfigureAwait(false);
            if (cat is not null)
            {
                categoryNames[id] = cat.Name;
            }
        }

        var response = planned
            .Select(p => BuildResponse(p, linkedInfo, sourceDescriptions, accountCategoryByPlanned, accountNames, categoryNames))
            .ToList();

        return Result.Success<IReadOnlyList<PlannedTransactionResponse>>(response);
    }

    private async Task<IReadOnlyDictionary<Guid, (Guid? AccountId, Guid? CategoryId)>> ResolveAccountAndCategoryAsync(
        Guid tenantId,
        IReadOnlyList<PlannedTransaction> planned,
        IReadOnlyDictionary<Guid, SourceDescriptionData> sourceDescriptions,
        CancellationToken cancellationToken)
    {
        var ledgerAccountCache = new Dictionary<Guid, Guid?>();

        async Task<Guid?> GetAccountForLedgerAsync(Guid ledgerId)
        {
            if (ledgerAccountCache.TryGetValue(ledgerId, out var cached))
            {
                return cached;
            }
            Account? acc = await _accountRepository.GetFirstByLedgerAsync(tenantId, ledgerId, cancellationToken).ConfigureAwait(false);
            ledgerAccountCache[ledgerId] = acc?.Id;
            return acc?.Id;
        }

        var result = new Dictionary<Guid, (Guid? AccountId, Guid? CategoryId)>();

        foreach (PlannedTransaction p in planned)
        {
            (Guid? AccountId, Guid? CategoryId) value = (null, null);

            if (p.SourceId.HasValue && sourceDescriptions.TryGetValue(p.SourceId.Value, out var data))
            {
                value = data.SourceType switch
                {
                    PlannedTransactionSourceType.InstallmentPlan when data.InstallmentPlan is { } plan => (plan.AccountId, plan.CategoryId),
                    PlannedTransactionSourceType.Bill when data.Bill is { } bill => (bill.PaymentAccountId, null),
                    PlannedTransactionSourceType.BillPayment when data.BillPayment is { } bp => (bp.AccountId, bp.CategoryId),
                    PlannedTransactionSourceType.TransferPlan => (await GetAccountForLedgerAsync(p.LedgerId).ConfigureAwait(false), null),
                    PlannedTransactionSourceType.Goal when data.Goal is { } goal => (
                        goal.ReserveAccountId ?? await GetAccountForLedgerAsync(goal.LedgerId).ConfigureAwait(false),
                        null),
                    _ => (null, null)
                };
            }

            result[p.Id] = value;
        }

        return result;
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

        var billPaymentIds = planned
            .Where(p => p.SourceId.HasValue && p.SourceType == PlannedTransactionSourceType.BillPayment)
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
            InstallmentPlan? plan = await _installmentPlanRepository.FindByIdAsync(tenantId, id, cancellationToken).ConfigureAwait(false);
            if (plan is not null)
            {
                result[plan.Id] = new SourceDescriptionData(PlannedTransactionSourceType.InstallmentPlan, plan, null, null, null, null);
            }
        }
        foreach (Guid id in billIds)
        {
            Bill? bill = await _billRepository.FindByIdAsync(tenantId, id, cancellationToken).ConfigureAwait(false);
            if (bill is not null)
            {
                result[bill.Id] = new SourceDescriptionData(PlannedTransactionSourceType.Bill, null, bill, null, null, null);
            }
        }
        foreach (Guid id in billPaymentIds)
        {
            BillPayment? billPayment = await _billPaymentRepository.FindByIdAsync(tenantId, id, cancellationToken).ConfigureAwait(false);
            if (billPayment is not null)
            {
                Bill? bill = await _billRepository.FindByIdAsync(tenantId, billPayment.BillId, cancellationToken).ConfigureAwait(false);
                result[billPayment.Id] = new SourceDescriptionData(PlannedTransactionSourceType.BillPayment, null, bill, billPayment, null, null);
            }
        }
        foreach (Guid id in transferIds)
        {
            TransferPlan? transfer = await _transferPlanRepository.FindByIdAsync(tenantId, id, cancellationToken).ConfigureAwait(false);
            if (transfer is not null)
            {
                result[transfer.Id] = new SourceDescriptionData(PlannedTransactionSourceType.TransferPlan, null, null, null, transfer, null);
            }
        }
        foreach (Guid id in goalIds)
        {
            Goal? goal = await _goalRepository.FindByIdAsync(tenantId, id, cancellationToken).ConfigureAwait(false);
            if (goal is not null)
            {
                result[goal.Id] = new SourceDescriptionData(PlannedTransactionSourceType.Goal, null, null, null, null, goal);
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
            PlannedTransactionSourceType.BillPayment when data.Bill is { } bill => bill.Name,
            PlannedTransactionSourceType.TransferPlan when data.TransferPlan is { } transfer => $"Transferência dia {transfer.DayOfMonth}",
            PlannedTransactionSourceType.Goal when data.Goal is { } goal => goal.Name,
            _ => $"{p.SourceType}"
        };
    }

    private static string BuildInstallmentPlanDescription(InstallmentPlan plan, DateOnly plannedDate)
    {
        if (plan.InstallmentCount == 1 && plan.Kind == InstallmentPlanKind.CreditCardPurchase)
        {
            return $"Compra à vista - {plan.Description}";
        }

        int installmentNumber = plan.GetInstallmentNumberForMonth(plannedDate.Year, plannedDate.Month);
        string prefix = plan.Kind == InstallmentPlanKind.DebtFinancing ? "Financiamento" : "Parcela";
        return $"{prefix} {installmentNumber}/{plan.InstallmentCount} - {plan.Description}";
    }

    private static PlannedTransactionResponse BuildResponse(
        PlannedTransaction p,
        IReadOnlyDictionary<Guid, LinkedTransactionInfo> linkedInfo,
        IReadOnlyDictionary<Guid, SourceDescriptionData> sourceDescriptions,
        IReadOnlyDictionary<Guid, (Guid? AccountId, Guid? CategoryId)> accountCategoryByPlanned,
        Dictionary<Guid, string> accountNames,
        Dictionary<Guid, string> categoryNames)
    {
        decimal? linkedAmount = null;
        DateOnly? linkedOccurredAt = null;
        decimal? amountVariance = null;
        int? dateVarianceDays = null;

        if (p.LinkedTransactionId.HasValue && linkedInfo.TryGetValue(p.LinkedTransactionId.Value, out LinkedTransactionInfo? info) && info is not null)
        {
            linkedAmount = info.Amount;
            linkedOccurredAt = info.OccurredAt;
            amountVariance = info.Amount - p.Amount;
            dateVarianceDays = (info.OccurredAt.ToDateTime(TimeOnly.MinValue) - p.PlannedDate.ToDateTime(TimeOnly.MinValue)).Days;
        }

        string? description = ResolveDescription(p, sourceDescriptions);

        Guid? accountId;
        Guid? categoryId;
        if (accountCategoryByPlanned.TryGetValue(p.Id, out var pair))
        {
            accountId = pair.AccountId;
            categoryId = pair.CategoryId;
        }
        else
        {
            accountId = null;
            categoryId = null;
        }
        string? accountName = accountId.HasValue && accountNames.TryGetValue(accountId.Value, out var an) ? an : null;
        string? categoryName = categoryId.HasValue && categoryNames.TryGetValue(categoryId.Value, out var cn) ? cn : null;

        return new PlannedTransactionResponse(
            p.Id,
            p.LedgerId,
            p.Amount,
            p.PlannedDate,
            p.SourceType,
            p.SourceId,
            p.Status,
            description,
            accountId,
            accountName,
            categoryId,
            categoryName,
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
        BillPayment? BillPayment,
        TransferPlan? TransferPlan,
        Goal? Goal);
}
