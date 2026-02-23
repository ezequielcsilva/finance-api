using Finance.Common.Application.Messaging;

namespace Finance.Modules.Products.Application.Products.GetProducts;

public sealed record GetProductsQuery : IQuery<IReadOnlyList<ProductResponse>>;
