using Finance.Common.Application.Messaging;

namespace Finance.Modules.Products.Application.Sales.GetSales;

public sealed record GetSalesQuery(DateTime? FromUtc, DateTime? ToUtc) : IQuery<IReadOnlyList<SaleResponse>>;
