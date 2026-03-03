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
        Guid? accountId,
        Guid? creditCardId,
        decimal amount,
        string description,
        RecurrenceFrequency frequency,
        DateTime startDateUtc,
        DateTime? endDateUtc,
        int? dayOfWeek,
        int? dayOfMonth,
        int? monthOfYear,
        Guid? categoryId,
        string? notes,
        DateTime createdAtUtc)
    {
        Id = id;
        TenantId = tenantId;
        AccountId = accountId;
        CreditCardId = creditCardId;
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
        CreatedAtUtc = createdAtUtc;
        NextOccurrenceUtc = ComputeInitialNextOccurrence(
            startDateUtc, createdAtUtc, frequency, dayOfWeek, dayOfMonth, monthOfYear, endDateUtc);
    }

    public Guid Id { get; private set; }
    public Guid TenantId { get; private set; }
    /// <summary>Obrigatório quando a regra é para conta.</summary>
    public Guid? AccountId { get; private set; }
    /// <summary>Obrigatório quando a regra é para cartão de crédito.</summary>
    public Guid? CreditCardId { get; private set; }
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

    /// <summary>True quando a regra gera transações em conta.</summary>
    public bool IsAccountRule => AccountId.HasValue;

    /// <summary>True quando a regra gera charges em cartão de crédito.</summary>
    public bool IsCreditCardRule => CreditCardId.HasValue;

    public static RecurringRule Create(
        Guid tenantId,
        Guid? accountId,
        Guid? creditCardId,
        decimal amount,
        string description,
        RecurrenceFrequency frequency,
        DateTime startDateUtc,
        DateTime nowUtc,
        DateTime? endDateUtc = null,
        int? dayOfWeek = null,
        int? dayOfMonth = null,
        int? monthOfYear = null,
        Guid? categoryId = null,
        string? notes = null)
    {
        bool hasAccount = accountId.HasValue && accountId.Value != Guid.Empty;
        bool hasCard = creditCardId.HasValue && creditCardId.Value != Guid.Empty;
        if (hasAccount == hasCard)
        {
            throw new ArgumentException("Exactly one of AccountId or CreditCardId must be provided.", nameof(accountId));
        }

        if (string.IsNullOrWhiteSpace(description))
        {
            throw new ArgumentException("Description is required.", nameof(description));
        }

        if (amount == 0)
        {
            throw new ArgumentException("Amount cannot be zero.", nameof(amount));
        }

        if (hasCard && amount > 0)
        {
            throw new ArgumentException("Credit card recurring rules must have amount <= 0 (expense).", nameof(amount));
        }

        if (hasCard && frequency != RecurrenceFrequency.Monthly)
        {
            throw new ArgumentException("Credit card recurring rules are always monthly.", nameof(frequency));
        }

        if (hasCard && endDateUtc.HasValue)
        {
            throw new ArgumentException("Credit card recurring rules have no end date; cancel by deactivating.", nameof(endDateUtc));
        }

        ValidateFrequencyParams(frequency, dayOfWeek, dayOfMonth, monthOfYear);
        ValidateStartDateMatchesRule(frequency, startDateUtc.Date, dayOfWeek, dayOfMonth, monthOfYear);

        return new RecurringRule(
            Guid.NewGuid(),
            tenantId,
            hasAccount ? accountId : null,
            hasCard ? creditCardId : null,
            amount,
            description.Trim(),
            frequency,
            startDateUtc.Date,
            endDateUtc?.Date,
            dayOfWeek,
            dayOfMonth,
            monthOfYear,
            categoryId,
            notes?.Trim(),
            nowUtc);
    }

    public void Update(
        DateTime nowUtc,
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
            if (IsCreditCardRule && frequency.Value != RecurrenceFrequency.Monthly)
            {
                throw new ArgumentException("Credit card recurring rules are always monthly; frequency cannot be changed.", nameof(frequency));
            }
            ValidateFrequencyParams(frequency.Value, dayOfWeek ?? DayOfWeek, dayOfMonth ?? DayOfMonth, monthOfYear ?? MonthOfYear);
            Frequency = frequency.Value;
            DayOfWeek = dayOfWeek;
            DayOfMonth = dayOfMonth;
            MonthOfYear = monthOfYear;
        }

        if (IsCreditCardRule && endDateUtc.HasValue)
        {
            throw new ArgumentException("Credit card recurring rules have no end date; cancel by deactivating.", nameof(endDateUtc));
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

        RecalculateNextOccurrence(nowUtc);
    }

    /// <summary>
    /// Recalcula NextOccurrenceUtc a partir de StartDateUtc e nowUtc.
    /// Usado na criação e no update quando parâmetros da regra mudam.
    /// </summary>
    public void RecalculateNextOccurrence(DateTime nowUtc)
    {
        NextOccurrenceUtc = ComputeInitialNextOccurrence(
            StartDateUtc, nowUtc, Frequency, DayOfWeek, DayOfMonth, MonthOfYear, EndDateUtc);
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

    /// <summary>
    /// Retorna as datas de ocorrência da regra no intervalo [rangeStart, rangeEnd], para projeção de saldo previsto.
    /// Inclui StartDateUtc como primeira ocorrência quando está no range.
    /// </summary>
    public IEnumerable<DateTime> GetOccurrenceDatesInRange(DateTime rangeStart, DateTime rangeEnd, int maxOccurrences = 365)
    {
        int count = 0;

        // Primeira ocorrência: StartDateUtc (quando está no range)
        DateTime cursor = StartDateUtc;
        if (cursor >= rangeStart && cursor <= rangeEnd && (!EndDateUtc.HasValue || cursor <= EndDateUtc.Value))
        {
            yield return cursor;
            count++;
        }

        while (count < maxOccurrences)
        {
            DateTime next = ComputeNextOccurrence(cursor, Frequency, DayOfWeek, DayOfMonth, MonthOfYear, EndDateUtc);
            if (next >= DateTime.MaxValue || next > rangeEnd)
            {
                yield break;
            }
            if (next >= rangeStart)
            {
                yield return next;
                count++;
            }
            cursor = next;
        }
    }

    internal static DateTime ComputeNextOccurrencePublic(
        DateTime from,
        RecurrenceFrequency frequency,
        int? dayOfWeek,
        int? dayOfMonth,
        int? monthOfYear,
        DateTime? endDateUtc) =>
        ComputeNextOccurrence(from, frequency, dayOfWeek, dayOfMonth, monthOfYear, endDateUtc);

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

    /// <summary>
    /// Valida que startDateUtc é uma ocorrência válida para a regra.
    /// Rejeita com ArgumentException (start_date_incompatible_with_rule) se não bater.
    /// </summary>
    private static void ValidateStartDateMatchesRule(
        RecurrenceFrequency frequency,
        DateTime startDateUtc,
        int? dayOfWeek,
        int? dayOfMonth,
        int? monthOfYear)
    {
        if (!IsValidOccurrence(startDateUtc, frequency, dayOfWeek, dayOfMonth, monthOfYear))
        {
            throw new ArgumentException(
                "Start date is incompatible with the recurrence rule (dayOfWeek/dayOfMonth/monthOfYear).",
                nameof(startDateUtc));
        }
    }

    private static bool IsValidOccurrence(
        DateTime date,
        RecurrenceFrequency frequency,
        int? dayOfWeek,
        int? dayOfMonth,
        int? monthOfYear)
    {
        return frequency switch
        {
            RecurrenceFrequency.Daily => true,
            RecurrenceFrequency.Weekly => (int)date.DayOfWeek == (dayOfWeek ?? 0),
            RecurrenceFrequency.Monthly => date.Day == Math.Min(dayOfMonth ?? 1, DateTime.DaysInMonth(date.Year, date.Month)),
            RecurrenceFrequency.Yearly => date.Month == (monthOfYear ?? 1) &&
                date.Day == Math.Min(dayOfMonth ?? 1, DateTime.DaysInMonth(date.Year, date.Month)),
            _ => true
        };
    }

    /// <summary>
    /// Calcula a próxima ocorrência ao criar/atualizar regra:
    /// - Se startDateUtc >= nowUtc e é válida: retorna startDateUtc
    /// - Se startDateUtc já passou ou não é válida: retorna primeira ocorrência >= nowUtc
    /// </summary>
    private static DateTime ComputeInitialNextOccurrence(
        DateTime startDateUtc,
        DateTime nowUtc,
        RecurrenceFrequency frequency,
        int? dayOfWeek,
        int? dayOfMonth,
        int? monthOfYear,
        DateTime? endDateUtc)
    {
        DateTime cursor = startDateUtc.Date;
        const int maxIterations = 366 * 10; // evita loop infinito
        int iterations = 0;

        while (iterations < maxIterations)
        {
            if (cursor >= nowUtc && IsValidOccurrence(cursor, frequency, dayOfWeek, dayOfMonth, monthOfYear))
            {
                if (endDateUtc.HasValue && cursor > endDateUtc.Value)
                {
                    return DateTime.MaxValue;
                }
                return cursor;
            }

            DateTime next = ComputeNextOccurrence(cursor, frequency, dayOfWeek, dayOfMonth, monthOfYear, endDateUtc);
            if (next >= DateTime.MaxValue)
            {
                return DateTime.MaxValue;
            }

            cursor = next;
            iterations++;
        }

        return DateTime.MaxValue;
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
