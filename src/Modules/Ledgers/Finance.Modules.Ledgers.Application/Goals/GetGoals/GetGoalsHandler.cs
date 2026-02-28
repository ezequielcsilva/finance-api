using Finance.Common.Application.Messaging;
using Finance.Common.Domain;
using Finance.Common.Application.Tenancy;
using Finance.Modules.Ledgers.Application.Accounts.GetAccounts;
using Finance.Modules.Ledgers.Domain;
using Finance.Modules.Ledgers.Domain.Goals;

namespace Finance.Modules.Ledgers.Application.Goals.GetGoals;

public sealed class GetGoalsHandler : IQueryHandler<GetGoalsQuery, GetGoalsResponse>
{
    private readonly IGoalRepository _goalRepository;
    private readonly IAccountBalanceReader _accountBalanceReader;
    private readonly ICurrentTenant _currentTenant;

    public GetGoalsHandler(
        IGoalRepository goalRepository,
        IAccountBalanceReader accountBalanceReader,
        ICurrentTenant currentTenant)
    {
        _goalRepository = goalRepository;
        _accountBalanceReader = accountBalanceReader;
        _currentTenant = currentTenant;
    }

    public async Task<Result<GetGoalsResponse>> Handle(GetGoalsQuery request, CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();

        IReadOnlyList<Goal> goals = await _goalRepository.GetByTenantAsync(tenantId, cancellationToken).ConfigureAwait(false);

        var reserveAccountIds = goals
            .Where(g => g.ReserveAccountId.HasValue)
            .Select(g => g.ReserveAccountId!.Value)
            .Distinct()
            .ToList();

        IReadOnlyDictionary<Guid, (Guid LedgerId, decimal Balance)> balances =
            reserveAccountIds.Count > 0
                ? await _accountBalanceReader.ReadAsync(tenantId, reserveAccountIds, cancellationToken).ConfigureAwait(false)
                : new Dictionary<Guid, (Guid LedgerId, decimal Balance)>();

        var dtos = goals.Select(g =>
        {
            decimal currentAmount = g.ReserveAccountId.HasValue
                && balances.TryGetValue(g.ReserveAccountId.Value, out var info)
                && info.LedgerId == g.LedgerId
                ? info.Balance
                : 0m;

            return new GoalDto(
                g.Id,
                g.LedgerId,
                g.Name,
                g.MonthlyContribution,
                g.TargetAmount,
                g.TargetDate,
                g.IsActive,
                g.ReserveAccountId,
                g.DayOfMonth,
                currentAmount);
        }).ToList();

        return Result.Success(new GetGoalsResponse(dtos));
    }
}
