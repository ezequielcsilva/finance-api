using Finance.Common.Application.Messaging;

namespace Finance.Modules.Receivables.Application.Customers.DeleteCustomer;

public sealed record DeleteCustomerCommand(Guid CustomerId) : ICommand;
