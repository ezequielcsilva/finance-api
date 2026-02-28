using Finance.Common.Domain;

namespace Finance.Modules.Products.Domain.Products;

public sealed class Product : Entity, ITenantEntity
{
    private Product()
    {
    }

    private Product(Guid id, Guid tenantId, string name, string sku, decimal price, int stockQuantity, string? category)
    {
        Id = id;
        TenantId = tenantId;
        Name = name;
        Sku = sku;
        Price = price;
        StockQuantity = stockQuantity;
        Category = category;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public Guid Id { get; private set; }
    public Guid TenantId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Sku { get; private set; } = string.Empty;
    public decimal Price { get; private set; }
    public int StockQuantity { get; private set; }
    public string? Category { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }

    public static Product Create(Guid tenantId, string name, string sku, decimal price, int stockQuantity = 0, string? category = null)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Product name is required", nameof(name));
        }

        if (string.IsNullOrWhiteSpace(sku))
        {
            throw new ArgumentException("Product SKU is required", nameof(sku));
        }

        if (price < 0)
        {
            throw new ArgumentException("Price cannot be negative", nameof(price));
        }

        if (stockQuantity < 0)
        {
            throw new ArgumentException("Stock quantity cannot be negative", nameof(stockQuantity));
        }

        return new Product(Guid.NewGuid(), tenantId, name.Trim(), sku.Trim().ToUpperInvariant(), price, stockQuantity, category?.Trim());
    }

    public void Update(string name, string sku, decimal price, int stockQuantity, string? category)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Product name is required", nameof(name));
        }

        if (string.IsNullOrWhiteSpace(sku))
        {
            throw new ArgumentException("Product SKU is required", nameof(sku));
        }

        if (price < 0)
        {
            throw new ArgumentException("Price cannot be negative", nameof(price));
        }

        if (stockQuantity < 0)
        {
            throw new ArgumentException("Stock quantity cannot be negative", nameof(stockQuantity));
        }

        Name = name.Trim();
        Sku = sku.Trim().ToUpperInvariant();
        Price = price;
        StockQuantity = stockQuantity;
        Category = category?.Trim();
    }

    public void AdjustStock(int delta)
    {
        int newQuantity = StockQuantity + delta;
        if (newQuantity < 0)
        {
            throw new InvalidOperationException("Stock quantity cannot be negative");
        }

        StockQuantity = newQuantity;
    }
}
