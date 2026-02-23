using Finance.Common.Application.Messaging;

namespace Finance.Modules.Receivables.Application.Customers.AnonymizeCustomer;

public sealed record AnonymizeCustomerCommand(Guid CustomerId) : ICommand;
