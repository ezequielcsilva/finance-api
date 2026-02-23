using Finance.Common.Application.Messaging;

namespace Finance.Modules.Receivables.Application.Customers.UpdateCustomer;

public sealed record UpdateCustomerCommand(Guid CustomerId, string Name) : ICommand;
