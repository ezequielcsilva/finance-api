using Finance.Common.Application.Messaging;

namespace Finance.Modules.Products.Application.Products.DeleteProduct;

public sealed record DeleteProductCommand(Guid ProductId) : ICommand;
