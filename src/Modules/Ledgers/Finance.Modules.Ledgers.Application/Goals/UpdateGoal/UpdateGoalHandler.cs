using Finance.Common.Application.Messaging;
using Finance.Common.Domain;
using Finance.Common.Application.Tenancy;
using Finance.Modules.Ledgers.Application.Abstractions.Data;
using Finance.Modules.Ledgers.Application.FinancialInsights;
using Finance.Modules.Ledgers.Application.Goals;
using Finance.Modules.Ledgers.Domain;
using Finance.Modules.Ledgers.Domain.Goals;
using Microsoft.Extensions.DependencyInjection;

namespace Finance.Modules.Ledgers.Application.Goals.UpdateGoal;

public sealed class UpdateGoalHandler : ICommandHandler<UpdateGoalCommand>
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

    public async Task<Result> Handle(UpdateGoalCommand request, CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();

        Goal? goal = await _goalRepository.FindByIdAsync(tenantId, request.GoalId, cancellationToken).ConfigureAwait(false);
        if (goal is null)
        {
            return Result.Failure(Error.NotFound("Goal.NotFound", "Goal not found"));
        }

        goal.Update(
            request.Name,
            request.MonthlyContribution,
            request.TargetAmount,
            request.TargetDate,
            request.IsActive,
            request.ReserveAccountId,
            request.DayOfMonth);

        await _unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        _ = Task.Run(async () =>
        {
            try
            {
                using IServiceScope scope = _scopeFactory.CreateScope();
                IFinancialInsightsOrchestrator orchestrator = scope.ServiceProvider.GetRequiredService<IFinancialInsightsOrchestrator>();
                await orchestrator.RefreshAlertsForTenantAsync(tenantId, FinancialInsightsTrigger.UpdateGoal, null, CancellationToken.None).ConfigureAwait(false);
            }
            catch
            {
                // Non-blocking fire-and-forget
            }
        }, CancellationToken.None);

        return Result.Success();
    }
}
