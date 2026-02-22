using Finance.Common.Domain;
using Finance.Modules.Receivables.Domain.Customers;

namespace Finance.Modules.Receivables.Domain.Receivables;

public sealed class Receivable : Entity, ITenantEntity
{
    private Receivable()
    {
    }

    private Receivable(
        Guid id,
        Guid tenantId,
        Guid ledgerId,
        Guid customerId,
        string description,
        decimal amount,
        DateOnly dueDate,
        DateTime issuedAtUtc,
        ReceivableStatus status,
        decimal paidAmount,
        DateTime? closedAtUtc)
    {
        Id = id;
        TenantId = tenantId;
        LedgerId = ledgerId;
        CustomerId = customerId;
        Description = description;
        Amount = amount;
        DueDate = dueDate;
        IssuedAtUtc = issuedAtUtc;
        Status = status;
        PaidAmount = paidAmount;
        ClosedAtUtc = closedAtUtc;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public Guid Id { get; private set; }
    public Guid TenantId { get; private set; }
    public Guid LedgerId { get; private set; }
    public Guid CustomerId { get; private set; }
    public Customers.Customer Customer { get; private set; } = null!;
    public string Description { get; private set; } = string.Empty;
    public decimal Amount { get; private set; }
    public DateOnly DueDate { get; private set; }
    public DateTime IssuedAtUtc { get; private set; }
    public ReceivableStatus Status { get; private set; }
    public decimal PaidAmount { get; private set; }
    public DateTime? ClosedAtUtc { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }

    public static Receivable Create(
        Guid tenantId,
        Guid ledgerId,
        Guid customerId,
        string description,
        decimal amount,
        DateOnly dueDate,
        DateTime issuedAtUtc)
    {
        if (amount <= 0)
        {
            throw new ArgumentException("Amount must be positive", nameof(amount));
        }

        return new Receivable(
            Guid.NewGuid(),
            tenantId,
            ledgerId,
            customerId,
            description,
            amount,
            dueDate,
            issuedAtUtc,
            ReceivableStatus.Open,
            0m,
            null);
    }

    public void ApplyPayment(decimal amount, DateTime occurredAtUtc)
    {
        if (Status == ReceivableStatus.Cancelled)
        {
            throw new InvalidOperationException("Cannot apply payment to cancelled receivable");
        }

        if (amount <= 0)
        {
            throw new ArgumentException("Payment amount must be positive", nameof(amount));
        }

        decimal remaining = Amount - PaidAmount;
        if (amount > remaining)
        {
            throw new ArgumentException($"Payment amount {amount} exceeds remaining {remaining}", nameof(amount));
        }

        PaidAmount += amount;

        if (PaidAmount >= Amount)
        {
            Status = ReceivableStatus.Paid;
            ClosedAtUtc = occurredAtUtc;
        }
    }

    public void Cancel()
    {
        if (PaidAmount > 0)
        {
            throw new InvalidOperationException("Cannot cancel receivable with payments applied");
        }

        Status = ReceivableStatus.Cancelled;
    }

    public void MarkOverdue()
    {
        if (Status == ReceivableStatus.Open && DateOnly.FromDateTime(DateTime.UtcNow) > DueDate)
        {
            Status = ReceivableStatus.Overdue;
        }
    }
}
