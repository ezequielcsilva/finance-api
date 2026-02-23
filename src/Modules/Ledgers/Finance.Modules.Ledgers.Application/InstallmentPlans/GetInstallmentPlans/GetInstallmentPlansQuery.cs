using Finance.Common.Application.Messaging;

namespace Finance.Modules.Ledgers.Application.InstallmentPlans.GetInstallmentPlans;

public sealed record GetInstallmentPlansQuery : IQuery<IReadOnlyList<InstallmentPlanResponse>>;
