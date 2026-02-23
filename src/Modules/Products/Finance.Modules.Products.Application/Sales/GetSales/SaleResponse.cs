namespace Finance.Modules.Products.Application.Sales.GetSales;

public sealed record SaleItemResponse(Guid ProductId, int Quantity, decimal UnitPrice, decimal LineTotal);

public sealed record SaleResponse(
    Guid Id,
    Guid CustomerId,
    Guid LedgerId,
    DateTime OccurredAtUtc,
    int PaymentType,
    string? Notes,
    decimal TotalAmount,
    Guid? ReceivableId,
    DateTime CreatedAtUtc,
    IReadOnlyList<SaleItemResponse> Items);
