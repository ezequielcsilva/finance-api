using Finance.Common.Domain;
using Finance.Common.Infrastructure.Tenancy;
using Finance.Modules.Ledger.Application.Abstractions.Data;
using Finance.Modules.Ledger.Application.FinancialInsights;
using Finance.Modules.Ledger.Application.Ledgers.CreateLedger;
using Finance.Modules.Ledger.Domain;
using Microsoft.Extensions.DependencyInjection;

namespace Finance.Modules.Ledger.Application.Goals.CreateGoal;

public sealed class CreateGoalHandler : ICreateGoalHandler
{
    private readonly IGoalRepository _goalRepository;
    private readonly ILedgerRepository _ledgerRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentTenant _currentTenant;
    private readonly IServiceScopeFactory _scopeFactory;

    public CreateGoalHandler(
        IGoalRepository goalRepository,
        ILedgerRepository ledgerRepository,
        IUnitOfWork unitOfWork,
        ICurrentTenant currentTenant,
        IServiceScopeFactory scopeFactory)
    {
        _goalRepository = goalRepository;
        _ledgerRepository = ledgerRepository;
        _unitOfWork = unitOfWork;
        _currentTenant = currentTenant;
        _scopeFactory = scopeFactory;
    }

    public async Task<Result<Guid>> Handle(CreateGoalCommand command, CancellationToken cancellationToken = default)
    {
        var tenantId = _currentTenant.GetRequiredTenantId();

        var ledger = await _ledgerRepository.FindByIdAsync(tenantId, command.LedgerId, cancellationToken);
        if (ledger is null)
        {
            return Result.Failure<Guid>(Error.NotFound("Ledger.NotFound", "Ledger not found"));
        }

        var goal = Goal.Create(
            tenantId,
            command.LedgerId,
            command.Name,
            command.MonthlyContribution,
            command.TargetAmount,
            command.TargetDate,
            command.IsActive);

        await _goalRepository.AddAsync(goal, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _ = Task.Run(async () =>
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var orchestrator = scope.ServiceProvider.GetRequiredService<IFinancialInsightsOrchestrator>();
                await orchestrator.RefreshAlertsForTenantAsync(tenantId, FinancialInsightsTrigger.CreateGoal, null, CancellationToken.None);
            }
            catch
            {
                // Non-blocking fire-and-forget
            }
        });

        return Result.Success(goal.Id);
    }
}
