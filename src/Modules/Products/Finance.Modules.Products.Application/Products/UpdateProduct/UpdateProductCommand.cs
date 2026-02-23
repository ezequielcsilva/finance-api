using Finance.Common.Application.Messaging;

namespace Finance.Modules.Products.Application.Products.UpdateProduct;

public sealed record UpdateProductCommand(
    Guid ProductId,
    string Name,
    string Sku,
    decimal Price,
    int StockQuantity,
    string? Category) : ICommand;
