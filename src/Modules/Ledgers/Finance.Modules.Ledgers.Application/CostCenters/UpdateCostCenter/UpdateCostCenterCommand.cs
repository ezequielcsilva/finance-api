using Finance.Common.Application.Messaging;

namespace Finance.Modules.Ledgers.Application.CostCenters.UpdateCostCenter;

public sealed record UpdateCostCenterCommand(Guid CostCenterId, string Name, string Code) : ICommand;
