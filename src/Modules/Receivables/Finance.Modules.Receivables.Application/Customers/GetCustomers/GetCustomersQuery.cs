using Finance.Common.Application.Messaging;

namespace Finance.Modules.Receivables.Application.Customers.GetCustomers;

public sealed record GetCustomersQuery : IQuery<IReadOnlyList<CustomerResponse>>;
