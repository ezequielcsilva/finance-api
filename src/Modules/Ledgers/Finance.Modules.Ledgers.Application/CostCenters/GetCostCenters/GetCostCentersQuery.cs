using Finance.Common.Application.Messaging;

namespace Finance.Modules.Ledgers.Application.CostCenters.GetCostCenters;

public sealed record GetCostCentersQuery : IQuery<IReadOnlyList<CostCenterResponse>>;
