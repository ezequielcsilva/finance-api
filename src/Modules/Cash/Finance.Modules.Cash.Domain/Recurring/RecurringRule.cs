using Finance.Common.Domain;

namespace Finance.Modules.Cash.Domain.Recurring;

/// <summary>
/// Regra de recorrência que gera transações automaticamente.
/// Frequência: Daily, Weekly (dia da semana), Monthly (dia do mês), Yearly (mês + dia).
/// </summary>
public sealed class RecurringRule : Entity, ITenantEntity
{
    private RecurringRule()
    {
    }

    private RecurringRule(
        Guid id,
        Guid tenantId,
        Guid accountId,
        decimal amount,
        string description,
        RecurrenceFrequency frequency,
        DateTime startDateUtc,
        DateTime? endDateUtc,
        int? dayOfWeek,
        int? dayOfMonth,
        int? monthOfYear,
        Guid? categoryId,
        string? notes)
    {
        Id = id;
        TenantId = tenantId;
        AccountId = accountId;
        Amount = amount;
        Description = description;
        Frequency = frequency;
        StartDateUtc = startDateUtc;
        EndDateUtc = endDateUtc;
        DayOfWeek = dayOfWeek;
        DayOfMonth = dayOfMonth;
        MonthOfYear = monthOfYear;
        CategoryId = categoryId;
        Notes = notes;
        IsActive = true;
        CreatedAtUtc = DateTime.UtcNow;
        NextOccurrenceUtc = ComputeNextOccurrence(startDateUtc, frequency, dayOfWeek, dayOfMonth, monthOfYear, endDateUtc);
    }

    public Guid Id { get; private set; }
    public Guid TenantId { get; private set; }
    public Guid AccountId { get; private set; }
    public decimal Amount { get; private set; }
    public string Description { get; private set; } = string.Empty;
    public RecurrenceFrequency Frequency { get; private set; }
    public DateTime StartDateUtc { get; private set; }
    public DateTime? EndDateUtc { get; private set; }
    /// <summary>0=Dom, 1=Seg...6=Sab (para Weekly).</summary>
    public int? DayOfWeek { get; private set; }
    /// <summary>1-31 (para Monthly e Yearly).</summary>
    public int? DayOfMonth { get; private set; }
    /// <summary>1-12 (para Yearly).</summary>
    public int? MonthOfYear { get; private set; }
    public Guid? CategoryId { get; private set; }
    public string? Notes { get; private set; }
    public bool IsActive { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
    public DateTime NextOccurrenceUtc { get; private set; }

    public static RecurringRule Create(
        Guid tenantId,
        Guid accountId,
        decimal amount,
        string description,
        RecurrenceFrequency frequency,
        DateTime startDateUtc,
        DateTime? endDateUtc = null,
        int? dayOfWeek = null,
        int? dayOfMonth = null,
        int? monthOfYear = null,
        Guid? categoryId = null,
        string? notes = null)
    {
        if (string.IsNullOrWhiteSpace(description))
        {
            throw new ArgumentException("Description is required.", nameof(description));
        }

        if (amount == 0)
        {
            throw new ArgumentException("Amount cannot be zero.", nameof(amount));
        }

        ValidateFrequencyParams(frequency, dayOfWeek, dayOfMonth, monthOfYear);

        return new RecurringRule(
            Guid.NewGuid(),
            tenantId,
            accountId,
            amount,
            description.Trim(),
            frequency,
            startDateUtc.Date,
            endDateUtc?.Date,
            dayOfWeek,
            dayOfMonth,
            monthOfYear,
            categoryId,
            notes?.Trim());
    }

    public void Update(
        decimal? amount = null,
        string? description = null,
        RecurrenceFrequency? frequency = null,
        DateTime? endDateUtc = null,
        int? dayOfWeek = null,
        int? dayOfMonth = null,
        int? monthOfYear = null,
        Guid? categoryId = null,
        string? notes = null,
        bool? isActive = null)
    {
        if (amount.HasValue && amount.Value != 0)
        {
            Amount = amount.Value;
        }

        if (description is not null && !string.IsNullOrWhiteSpace(description))
        {
            Description = description.Trim();
        }

        if (frequency.HasValue)
        {
            ValidateFrequencyParams(frequency.Value, dayOfWeek ?? DayOfWeek, dayOfMonth ?? DayOfMonth, monthOfYear ?? MonthOfYear);
            Frequency = frequency.Value;
            DayOfWeek = dayOfWeek;
            DayOfMonth = dayOfMonth;
            MonthOfYear = monthOfYear;
        }

        if (endDateUtc.HasValue)
        {
            EndDateUtc = endDateUtc.Value.Date;
        }

        if (categoryId.HasValue)
        {
            CategoryId = categoryId.Value == Guid.Empty ? null : categoryId;
        }

        if (notes is not null)
        {
            Notes = string.IsNullOrWhiteSpace(notes) ? null : notes.Trim();
        }

        if (isActive.HasValue)
        {
            IsActive = isActive.Value;
        }

        AdvanceNextOccurrence();
    }

    /// <summary>
    /// Avança NextOccurrenceUtc para a próxima data após a data processada.
    /// Chamado pelo job após criar a transação.
    /// </summary>
    public void AdvanceNextOccurrence()
    {
        NextOccurrenceUtc = ComputeNextOccurrence(
            NextOccurrenceUtc,
            Frequency,
            DayOfWeek,
            DayOfMonth,
            MonthOfYear,
            EndDateUtc);
    }

    public void Deactivate()
    {
        IsActive = false;
    }

    private static void ValidateFrequencyParams(
        RecurrenceFrequency frequency,
        int? dayOfWeek,
        int? dayOfMonth,
        int? monthOfYear)
    {
        switch (frequency)
        {
            case RecurrenceFrequency.Weekly when !dayOfWeek.HasValue || dayOfWeek.Value < 0 || dayOfWeek.Value > 6:
                throw new ArgumentException("DayOfWeek (0-6) is required for Weekly frequency.", nameof(dayOfWeek));
            case RecurrenceFrequency.Monthly when !dayOfMonth.HasValue || dayOfMonth.Value < 1 || dayOfMonth.Value > 31:
                throw new ArgumentException("DayOfMonth (1-31) is required for Monthly frequency.", nameof(dayOfMonth));
            case RecurrenceFrequency.Yearly when !dayOfMonth.HasValue || dayOfMonth.Value < 1 || dayOfMonth.Value > 31:
                throw new ArgumentException("DayOfMonth (1-31) is required for Yearly frequency.", nameof(dayOfMonth));
            case RecurrenceFrequency.Yearly when !monthOfYear.HasValue || monthOfYear.Value < 1 || monthOfYear.Value > 12:
                throw new ArgumentException("MonthOfYear (1-12) is required for Yearly frequency.", nameof(monthOfYear));
        }
    }

    private static DateTime ComputeNextOccurrence(
        DateTime from,
        RecurrenceFrequency frequency,
        int? dayOfWeek,
        int? dayOfMonth,
        int? monthOfYear,
        DateTime? endDateUtc)
    {
        DateTime next = frequency switch
        {
            RecurrenceFrequency.Daily => from.AddDays(1),
            RecurrenceFrequency.Weekly => ComputeNextWeekly(from, dayOfWeek ?? 0),
            RecurrenceFrequency.Monthly => ComputeNextMonthly(from, dayOfMonth ?? 1),
            RecurrenceFrequency.Yearly => ComputeNextYearly(from, dayOfMonth ?? 1, monthOfYear ?? 1),
            _ => from.AddDays(1)
        };

        if (endDateUtc.HasValue && next > endDateUtc.Value)
        {
            return DateTime.MaxValue;
        }

        return next;
    }

    private static DateTime ComputeNextWeekly(DateTime from, int dayOfWeek)
    {
        int currentDay = (int)from.DayOfWeek;
        int daysToAdd = (dayOfWeek - currentDay + 7) % 7;
        if (daysToAdd == 0)
        {
            daysToAdd = 7;
        }
        return from.AddDays(daysToAdd);
    }

    private static DateTime ComputeNextMonthly(DateTime from, int dayOfMonth)
    {
        DateTime next = from.AddMonths(1);
        int maxDay = DateTime.DaysInMonth(next.Year, next.Month);
        int targetDay = Math.Min(dayOfMonth, maxDay);
        return new DateTime(next.Year, next.Month, targetDay, 0, 0, 0, DateTimeKind.Utc);
    }

    private static DateTime ComputeNextYearly(DateTime from, int dayOfMonth, int monthOfYear)
    {
        DateTime next = from.AddYears(1);
        next = new DateTime(next.Year, monthOfYear, 1, 0, 0, 0, DateTimeKind.Utc);
        int maxDay = DateTime.DaysInMonth(next.Year, next.Month);
        int targetDay = Math.Min(dayOfMonth, maxDay);
        return new DateTime(next.Year, next.Month, targetDay, 0, 0, 0, DateTimeKind.Utc);
    }
}
