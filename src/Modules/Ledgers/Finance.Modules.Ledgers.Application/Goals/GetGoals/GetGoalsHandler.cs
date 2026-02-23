using Finance.Common.Application.Messaging;
using Finance.Common.Domain;
using Finance.Common.Application.Tenancy;
using Finance.Modules.Ledgers.Domain;

namespace Finance.Modules.Ledgers.Application.Goals.GetGoals;

public sealed class GetGoalsHandler : IQueryHandler<GetGoalsQuery, GetGoalsResponse>
{
    private readonly IGoalRepository _goalRepository;
    private readonly ICurrentTenant _currentTenant;

    public GetGoalsHandler(IGoalRepository goalRepository, ICurrentTenant currentTenant)
    {
        _goalRepository = goalRepository;
        _currentTenant = currentTenant;
    }

    public async Task<Result<GetGoalsResponse>> Handle(GetGoalsQuery request, CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();

        IReadOnlyList<Goal> goals = await _goalRepository.GetByTenantAsync(tenantId, cancellationToken);

        var dtos = goals.Select(g => new GoalDto(
            g.Id,
            g.LedgerId,
            g.Name,
            g.MonthlyContribution,
            g.TargetAmount,
            g.TargetDate,
            g.IsActive,
            g.ReserveAccountId,
            g.DayOfMonth)).ToList();

        return Result.Success(new GetGoalsResponse(dtos));
    }
}
