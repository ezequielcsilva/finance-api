using Finance.Common.Domain;

namespace Finance.Modules.Ledgers.Domain.Bills;

/// <summary>
/// Registra um pagamento de conta a ser pago com cartão de crédito.
/// Gera uma planned transaction em vez de transação real, pois o débito só ocorre na fatura.
/// </summary>
public sealed class BillPayment : Entity, ITenantEntity
{
    private BillPayment()
    {
    }

    private BillPayment(
        Guid id,
        Guid tenantId,
        Guid billId,
        Guid accountId,
        Guid? categoryId,
        decimal amount,
        DateOnly plannedDate)
    {
        Id = id;
        TenantId = tenantId;
        BillId = billId;
        AccountId = accountId;
        CategoryId = categoryId;
        Amount = amount;
        PlannedDate = plannedDate;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public Guid Id { get; private set; }

    public Guid TenantId { get; private set; }

    public Guid BillId { get; private set; }

    public Guid AccountId { get; private set; }

    public Guid? CategoryId { get; private set; }

    public decimal Amount { get; private set; }

    public DateOnly PlannedDate { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    public static BillPayment Create(
        Guid tenantId,
        Guid billId,
        Guid accountId,
        Guid? categoryId,
        decimal amount,
        DateOnly plannedDate)
    {
        return new BillPayment(
            Guid.NewGuid(),
            tenantId,
            billId,
            accountId,
            categoryId,
            amount,
            plannedDate);
    }
}
