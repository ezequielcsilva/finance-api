using Finance.Common.Application.Messaging;
using Finance.Common.Domain;
using Finance.Common.Application.Tenancy;
using Finance.Modules.Ledgers.Application.Abstractions.Data;
using Finance.Modules.Ledgers.Application.FinancialInsights;
using Finance.Modules.Ledgers.Application.Ledgers.CreateLedger;
using Finance.Modules.Ledgers.Application.TransferPlans;
using Finance.Modules.Ledgers.Domain;
using Finance.Modules.Ledgers.Domain.Ledgers;
using Microsoft.Extensions.DependencyInjection;

namespace Finance.Modules.Ledgers.Application.TransferPlans.CreateTransferPlan;

public sealed class CreateTransferPlanHandler : ICommandHandler<CreateTransferPlanCommand, Guid>
{
    private readonly ITransferPlanRepository _transferPlanRepository;
    private readonly ILedgerRepository _ledgerRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentTenant _currentTenant;
    private readonly IServiceScopeFactory _scopeFactory;

    public CreateTransferPlanHandler(
        ITransferPlanRepository transferPlanRepository,
        ILedgerRepository ledgerRepository,
        IUnitOfWork unitOfWork,
        ICurrentTenant currentTenant,
        IServiceScopeFactory scopeFactory)
    {
        _transferPlanRepository = transferPlanRepository;
        _ledgerRepository = ledgerRepository;
        _unitOfWork = unitOfWork;
        _currentTenant = currentTenant;
        _scopeFactory = scopeFactory;
    }

    public async Task<Result<Guid>> Handle(CreateTransferPlanCommand request, CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();

        Ledger? fromLedger = await _ledgerRepository.FindByIdAsync(tenantId, request.FromLedgerId, cancellationToken).ConfigureAwait(false);
        if (fromLedger is null)
        {
            return Result.Failure<Guid>(Error.NotFound("Ledger.NotFound", "From ledger not found"));
        }

        Ledger? toLedger = await _ledgerRepository.FindByIdAsync(tenantId, request.ToLedgerId, cancellationToken).ConfigureAwait(false);
        if (toLedger is null)
        {
            return Result.Failure<Guid>(Error.NotFound("Ledger.NotFound", "To ledger not found"));
        }

        if (request.DayOfMonth is < 1 or > 31)
        {
            return Result.Failure<Guid>(Error.Failure("TransferPlan.InvalidDay", "Day of month must be between 1 and 31"));
        }

        var transferPlan = TransferPlan.Create(
            tenantId,
            request.FromLedgerId,
            request.ToLedgerId,
            request.RuleType,
            request.DayOfMonth,
            request.AmountType,
            request.FixedAmount,
            request.TransferKind,
            request.IsEnabled);

        await _transferPlanRepository.AddAsync(transferPlan, cancellationToken).ConfigureAwait(false);
        await _unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        _ = Task.Run(async () =>
        {
            try
            {
                using IServiceScope scope = _scopeFactory.CreateScope();
                IFinancialInsightsOrchestrator orchestrator = scope.ServiceProvider.GetRequiredService<IFinancialInsightsOrchestrator>();
                await orchestrator.RefreshAlertsForTenantAsync(tenantId, FinancialInsightsTrigger.CreateTransferPlan, null, CancellationToken.None).ConfigureAwait(false);
            }
            catch
            {
                // Non-blocking fire-and-forget
            }
        }, CancellationToken.None);

        return Result.Success(transferPlan.Id);
    }
}
