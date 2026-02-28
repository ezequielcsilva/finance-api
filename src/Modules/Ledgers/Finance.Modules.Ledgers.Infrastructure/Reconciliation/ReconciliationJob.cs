using Finance.Modules.Ledgers.Application.Reconciliation;
using Finance.Modules.Ledgers.Application.Abstractions.Data;
using Finance.Modules.Ledgers.Domain.Reconciliation;
using Microsoft.Extensions.Logging;
using Quartz;

namespace Finance.Modules.Ledgers.Infrastructure.Reconciliation;

[DisallowConcurrentExecution]
internal sealed class ReconciliationJob : IJob
{
    private readonly IGetPotentialDuplicatesRepository _getDuplicatesRepository;
    private readonly IReconciliationRepository _reconciliationRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<ReconciliationJob> _logger;

    public ReconciliationJob(
        IGetPotentialDuplicatesRepository getDuplicatesRepository,
        IReconciliationRepository reconciliationRepository,
        IUnitOfWork unitOfWork,
        ILogger<ReconciliationJob> logger)
    {
        _getDuplicatesRepository = getDuplicatesRepository;
        _reconciliationRepository = reconciliationRepository;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task Execute(IJobExecutionContext context)
    {
        _logger.LogInformation("Reconciliation job started - detecting potential duplicate transactions");

        DateOnly to = DateOnly.FromDateTime(DateTime.UtcNow);
        DateOnly from = to.AddMonths(-3); // Check last 3 months

        IReadOnlyList<PotentialDuplicateGroup> duplicates = await _getDuplicatesRepository
            .GetPotentialDuplicatesAsync(from, to, context.CancellationToken)
            .ConfigureAwait(false);

        if (duplicates.Count == 0)
        {
            _logger.LogInformation("Reconciliation job completed - no potential duplicates found");
            return;
        }

        List<ReconciliationDiscrepancy> discrepancies = new();
        foreach (PotentialDuplicateGroup g in duplicates)
        {
            bool exists = await _reconciliationRepository.ExistsPendingForTransactionGroupAsync(
                g.TenantId,
                g.AccountId,
                g.OccurredDate,
                g.Amount,
                g.Description,
                context.CancellationToken)
                .ConfigureAwait(false);
            if (exists)
            {
                continue;
            }

            discrepancies.Add(ReconciliationDiscrepancy.Create(
                g.TenantId,
                g.AccountId,
                ReconciliationDiscrepancyType.PotentialDuplicate,
                g.TransactionIds,
                g.Amount,
                g.OccurredDate,
                g.Description));
        }

        if (discrepancies.Count == 0)
        {
            _logger.LogInformation("Reconciliation job completed - all potential duplicates already flagged");
            return;
        }

        await _reconciliationRepository.AddRangeAsync(discrepancies, context.CancellationToken).ConfigureAwait(false);
        await _unitOfWork.SaveChangesAsync(context.CancellationToken).ConfigureAwait(false);

        if (_logger.IsEnabled(LogLevel.Information))
        {
            int totalTransactions = discrepancies.Sum(d =>
                System.Text.Json.JsonSerializer.Deserialize<string[]>(d.TransactionIdsJson)?.Length ?? 0);
            _logger.LogInformation(
                "Reconciliation job completed - found {Count} potential duplicate groups ({TotalTransactions} transactions)",
                discrepancies.Count,
                totalTransactions);
        }
    }
}
