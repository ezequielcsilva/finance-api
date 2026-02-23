using Finance.Common.Application.Messaging;

namespace Finance.Modules.Products.Application.Sales.CreateSale;

public sealed record SaleItemRequest(Guid ProductId, int Quantity, decimal UnitPrice);

public sealed record CreateSaleCommand(
    Guid CustomerId,
    Guid LedgerId,
    DateTime OccurredAtUtc,
    int PaymentType,
    string? Notes,
    IReadOnlyList<SaleItemRequest> Items) : ICommand<Guid>;
