using Finance.Common.Application.Messaging;

namespace Finance.Modules.Products.Application.Products.CreateProduct;

public sealed record CreateProductCommand(
    string Name,
    string Sku,
    decimal Price,
    int StockQuantity = 0,
    string? Category = null) : ICommand<Guid>;
