using Finance.Common.Application.Messaging;

namespace Finance.Modules.Receivables.Application.Customers.CreateCustomer;

public sealed record CreateCustomerCommand(string Name) : ICommand<Guid>;
