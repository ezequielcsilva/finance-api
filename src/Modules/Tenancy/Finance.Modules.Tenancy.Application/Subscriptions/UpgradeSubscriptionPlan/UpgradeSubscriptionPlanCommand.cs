using Finance.Common.Application.Messaging;

namespace Finance.Modules.Tenancy.Application.Subscriptions.UpgradeSubscriptionPlan;

public sealed record UpgradeSubscriptionPlanCommand(Guid TenantId, string TargetPlanCode) : ICommand;
