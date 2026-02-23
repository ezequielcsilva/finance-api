namespace Finance.Modules.Receivables.Application.Customers.GetCustomers;

public sealed record CustomerResponse(Guid Id, string Name, DateTime CreatedAtUtc);
