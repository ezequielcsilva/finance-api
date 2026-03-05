using Finance.Common.Domain;

namespace Finance.Modules.CreditCards.Domain.Statements;

public sealed class Statement : Entity, ITenantEntity
{
    private Statement() { }

    public Statement(
        Guid id,
        Guid tenantId,
        Guid cardId,
        int year,
        int month,
        DateOnly dueDate,
        string status,
        decimal totalCharges,
        decimal totalPayments,
        DateTime periodStartAtUtc,
        DateTime periodEndAtUtc,
        DateTime? closingAtUtc)
    {
        Id = id;
        TenantId = tenantId;
        CardId = cardId;
        Year = year;
        Month = month;
        DueDate = dueDate;
        Status = status;
        TotalCharges = totalCharges;
        TotalPayments = totalPayments;
        PeriodStartAtUtc = periodStartAtUtc;
        PeriodEndAtUtc = periodEndAtUtc;
        ClosingAtUtc = closingAtUtc;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public Guid Id { get; private set; }
    public Guid TenantId { get; private set; }
    public Guid CardId { get; private set; }
    public int Year { get; private set; }
    public int Month { get; private set; }
    public DateOnly DueDate { get; private set; }
    public string Status { get; private set; } = "Open";
    public decimal TotalCharges { get; private set; }
    public decimal TotalPayments { get; private set; }
    public DateTime PeriodStartAtUtc { get; private set; }
    public DateTime PeriodEndAtUtc { get; private set; }
    public DateTime? ClosingAtUtc { get; private set; }
    public DateTime? ClosedAtUtc { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }

    public void Close()
    {
        ClosedAtUtc = DateTime.UtcNow;
    }

    public void AddCharge(decimal amount)
    {
        TotalCharges += amount;
    }

    public void AddPayment(decimal amount)
    {
        TotalPayments += amount;
        if (TotalPayments >= TotalCharges && Status == "Open")
        {
            Status = "Paid";
        }
    }
}
