using Finance.Common.Application.Messaging;

namespace Finance.Modules.Ledgers.Application.CostCenters.CreateCostCenter;

public sealed record CreateCostCenterCommand(string Name, string Code) : ICommand<Guid>;
