using Finance.Common.Domain;

namespace Finance.Modules.Products.Domain.Sales;

public sealed class Sale : Entity, ITenantEntity
{
    private readonly List<SaleItem> _items = [];

    private Sale()
    {
    }

    private Sale(Guid id, Guid tenantId, Guid customerId, Guid ledgerId, DateTime occurredAtUtc, SalePaymentType paymentType, string? notes)
    {
        Id = id;
        TenantId = tenantId;
        CustomerId = customerId;
        LedgerId = ledgerId;
        OccurredAtUtc = occurredAtUtc;
        PaymentType = paymentType;
        Notes = notes;
        CreatedAtUtc = DateTime.UtcNow;
        TotalAmount = 0m;
    }

    public Guid Id { get; private set; }
    public Guid TenantId { get; private set; }
    public Guid CustomerId { get; private set; }
    public Guid LedgerId { get; private set; }
    public DateTime OccurredAtUtc { get; private set; }
    public SalePaymentType PaymentType { get; private set; }
    public string? Notes { get; private set; }
    public decimal TotalAmount { get; private set; }
    public Guid? ReceivableId { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }

    public IReadOnlyList<SaleItem> Items => _items.AsReadOnly();

    public static Sale Create(Guid tenantId, Guid customerId, Guid ledgerId, DateTime occurredAtUtc, SalePaymentType paymentType, string? notes = null)
    {
        return new Sale(Guid.NewGuid(), tenantId, customerId, ledgerId, occurredAtUtc, paymentType, notes?.Trim());
    }

    public void AddItem(Guid productId, int quantity, decimal unitPrice)
    {
        if (quantity <= 0)
        {
            throw new ArgumentException("Quantity must be positive", nameof(quantity));
        }

        if (unitPrice < 0)
        {
            throw new ArgumentException("Unit price cannot be negative", nameof(unitPrice));
        }

        decimal lineTotal = quantity * unitPrice;
        var item = new SaleItem(Guid.NewGuid(), Id, productId, quantity, unitPrice, lineTotal);
        _items.Add(item);
        TotalAmount += lineTotal;
    }

    public void SetReceivableId(Guid receivableId)
    {
        ReceivableId = receivableId;
    }
}
