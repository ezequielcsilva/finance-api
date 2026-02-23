namespace Finance.Modules.Products.Domain.Sales;

public sealed class SaleItem
{
    private SaleItem()
    {
    }

    internal SaleItem(Guid id, Guid saleId, Guid productId, int quantity, decimal unitPrice, decimal lineTotal)
    {
        Id = id;
        SaleId = saleId;
        ProductId = productId;
        Quantity = quantity;
        UnitPrice = unitPrice;
        LineTotal = lineTotal;
    }

    public Guid Id { get; private set; }
    public Guid SaleId { get; private set; }
    public Guid ProductId { get; private set; }
    public int Quantity { get; private set; }
    public decimal UnitPrice { get; private set; }
    public decimal LineTotal { get; private set; }
}
