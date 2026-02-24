using Finance.Common.Application.Messaging;
using Finance.Modules.Tenants.Domain;

namespace Finance.Modules.Tenants.Application.Subscriptions.UpgradeSubscriptionPlan;

public sealed record UpgradeSubscriptionPlanCommand(Guid TenantId, Plan NewPlan) : ICommand;
