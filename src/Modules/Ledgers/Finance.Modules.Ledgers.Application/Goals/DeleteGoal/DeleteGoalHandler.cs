using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Ledgers.Application.Abstractions.Data;
using Finance.Modules.Ledgers.Application.FinancialInsights;
using Finance.Modules.Ledgers.Application.Goals;
using Finance.Modules.Ledgers.Domain.Goals;
using Microsoft.Extensions.DependencyInjection;

namespace Finance.Modules.Ledgers.Application.Goals.DeleteGoal;

public sealed class DeleteGoalHandler : ICommandHandler<DeleteGoalCommand>
{
    private readonly IGoalRepository _repository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentTenant _currentTenant;
    private readonly ICurrentUser _currentUser;
    private readonly IServiceScopeFactory _scopeFactory;

    public DeleteGoalHandler(
        IGoalRepository repository,
        IUnitOfWork unitOfWork,
        ICurrentTenant currentTenant,
        ICurrentUser currentUser,
        IServiceScopeFactory scopeFactory)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _currentTenant = currentTenant;
        _currentUser = currentUser;
        _scopeFactory = scopeFactory;
    }

    public async Task<Result> Handle(DeleteGoalCommand request, CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();

        Goal? goal = await _repository.FindByIdAsync(tenantId, request.GoalId, cancellationToken).ConfigureAwait(false);
        if (goal is null)
        {
            return Result.Failure(Error.NotFound("Goal.NotFound", "Goal not found"));
        }

        goal.PrepareForDeletion(_currentUser.UserId);
        _repository.Remove(goal);
        await _unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        _ = Task.Run(async () =>
        {
            try
            {
                using IServiceScope scope = _scopeFactory.CreateScope();
                IFinancialInsightsOrchestrator orchestrator = scope.ServiceProvider.GetRequiredService<IFinancialInsightsOrchestrator>();
                await orchestrator.RefreshAlertsForTenantAsync(tenantId, FinancialInsightsTrigger.DeleteGoal, null, CancellationToken.None).ConfigureAwait(false);
            }
            catch
            {
                // Non-blocking fire-and-forget
            }
        }, CancellationToken.None);

        return Result.Success();
    }
}
