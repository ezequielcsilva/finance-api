using Finance.Common.Domain;
using Finance.Common.Infrastructure.Tenancy;
using Finance.Modules.Ledger.Application.Abstractions.Data;
using Finance.Modules.Ledger.Application.FinancialInsights;
using Finance.Modules.Ledger.Application.Goals;
using Microsoft.Extensions.DependencyInjection;

namespace Finance.Modules.Ledger.Application.Goals.UpdateGoal;

public sealed class UpdateGoalHandler : IUpdateGoalHandler
{
    private readonly IGoalRepository _goalRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentTenant _currentTenant;
    private readonly IServiceScopeFactory _scopeFactory;

    public UpdateGoalHandler(
        IGoalRepository goalRepository,
        IUnitOfWork unitOfWork,
        ICurrentTenant currentTenant,
        IServiceScopeFactory scopeFactory)
    {
        _goalRepository = goalRepository;
        _unitOfWork = unitOfWork;
        _currentTenant = currentTenant;
        _scopeFactory = scopeFactory;
    }

    public async Task<Result> Handle(UpdateGoalCommand command, CancellationToken cancellationToken = default)
    {
        var tenantId = _currentTenant.GetRequiredTenantId();

        var goal = await _goalRepository.FindByIdAsync(tenantId, command.GoalId, cancellationToken);
        if (goal is null)
        {
            return Result.Failure(Error.NotFound("Goal.NotFound", "Goal not found"));
        }

        goal.Update(
            command.Name,
            command.MonthlyContribution,
            command.TargetAmount,
            command.TargetDate,
            command.IsActive);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _ = Task.Run(async () =>
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var orchestrator = scope.ServiceProvider.GetRequiredService<IFinancialInsightsOrchestrator>();
                await orchestrator.RefreshAlertsForTenantAsync(tenantId, FinancialInsightsTrigger.UpdateGoal, null, CancellationToken.None);
            }
            catch
            {
                // Non-blocking fire-and-forget
            }
        });

        return Result.Success();
    }
}
