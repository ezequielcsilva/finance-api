namespace Finance.Modules.Products.Application.Products.GetProducts;

public sealed record ProductResponse(
    Guid Id,
    string Name,
    string Sku,
    decimal Price,
    int StockQuantity,
    string? Category,
    DateTime CreatedAtUtc);
