using Finance.Common.Domain;

namespace Finance.Modules.Cash.Domain.LedgerPeriods;

public sealed class LedgerPeriod : Entity, ITenantEntity
{
    private LedgerPeriod()
    {
    }

    private LedgerPeriod(
        Guid id,
        Guid tenantId,
        Guid ledgerId,
        int year,
        int month,
        bool isClosed,
        DateTime? closedAtUtc,
        Guid? closedByUserId)
    {
        Id = id;
        TenantId = tenantId;
        LedgerId = ledgerId;
        Year = year;
        Month = month;
        IsClosed = isClosed;
        ClosedAtUtc = closedAtUtc;
        ClosedByUserId = closedByUserId;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public Guid Id { get; private set; }

    public Guid TenantId { get; private set; }

    public Guid LedgerId { get; private set; }

    public int Year { get; private set; }

    public int Month { get; private set; }

    public bool IsClosed { get; private set; }

    public DateTime? ClosedAtUtc { get; private set; }

    public Guid? ClosedByUserId { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    public static LedgerPeriod Create(Guid tenantId, Guid ledgerId, int year, int month)
    {
        return new LedgerPeriod(
            Guid.NewGuid(),
            tenantId,
            ledgerId,
            year,
            month,
            isClosed: false,
            closedAtUtc: null,
            closedByUserId: null);
    }

    public void Close(Guid closedByUserId)
    {
        if (IsClosed)
        {
            throw new InvalidOperationException("Period is already closed");
        }

        IsClosed = true;
        ClosedAtUtc = DateTime.UtcNow;
        ClosedByUserId = closedByUserId;
    }

    public void Reopen()
    {
        if (!IsClosed)
        {
            throw new InvalidOperationException("Period is not closed");
        }

        IsClosed = false;
        ClosedAtUtc = null;
        ClosedByUserId = null;
    }
}
