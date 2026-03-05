using Finance.Common.Application.Messaging;

namespace Finance.Modules.Tenancy.Application.Plans.UpdatePlan;

public sealed record UpdatePlanCommand(
    Guid PlanId,
    string Name,
    bool IsActive,
    string? StripeProductId,
    string? StripePriceId) : ICommand;
