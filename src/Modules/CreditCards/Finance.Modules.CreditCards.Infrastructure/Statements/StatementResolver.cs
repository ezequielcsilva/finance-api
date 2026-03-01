using Finance.Modules.CreditCards.Application.Abstractions.Data;
using Finance.Modules.CreditCards.Application.Statements;
using Finance.Modules.CreditCards.Domain.Cards;
using Finance.Modules.CreditCards.Domain.Statements;

namespace Finance.Modules.CreditCards.Infrastructure.Statements;

internal sealed class StatementResolver : IStatementResolver
{
    private readonly IStatementRepository _statementRepository;
    private readonly IUnitOfWork _unitOfWork;

    public StatementResolver(IStatementRepository statementRepository, IUnitOfWork unitOfWork)
    {
        _statementRepository = statementRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Statement> GetOrCreateForCardAndOccurredAtAsync(Card card, DateTime occurredAtUtc, CancellationToken cancellationToken = default)
    {
        (int year, int month) = ComputeStatementYearMonth(card.ClosingDay, occurredAtUtc);

        Statement? existing = await _statementRepository.FindByCardAndYearMonthAsync(card.TenantId, card.Id, year, month, cancellationToken);
        if (existing is not null)
        {
            return existing;
        }

        DateOnly dueDate = ComputeDueDate(year, month, card.DueDay);
        (DateTime periodStart, DateTime periodEnd) = ComputePeriodBounds(year, month, card.ClosingDay);

        var statement = new Statement(
            Guid.NewGuid(),
            card.TenantId,
            card.Id,
            year,
            month,
            dueDate,
            "Open",
            0m,
            0m,
            periodStart,
            periodEnd,
            null);

        await _statementRepository.AddAsync(statement, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return statement;
    }

    /// <summary>
    /// If day(occurredAtUtc) &lt;= closing_day: statement is (year, month) of occurredAtUtc.
    /// Otherwise: statement is next calendar month.
    /// </summary>
    private static (int year, int month) ComputeStatementYearMonth(int closingDay, DateTime occurredAtUtc)
    {
        int day = occurredAtUtc.Day;
        int year = occurredAtUtc.Year;
        int month = occurredAtUtc.Month;

        if (day <= closingDay)
        {
            return (year, month);
        }

        month++;
        if (month > 12)
        {
            month = 1;
            year++;
        }

        return (year, month);
    }

    private static DateOnly ComputeDueDate(int year, int month, int dueDay)
    {
        int maxDay = DateTime.DaysInMonth(year, month);
        int day = Math.Min(dueDay, maxDay);
        return new DateOnly(year, month, day);
    }

    private static (DateTime periodStart, DateTime periodEnd) ComputePeriodBounds(int year, int month, int closingDay)
    {
        int prevMonth = month - 1;
        int prevYear = year;
        if (prevMonth < 1)
        {
            prevMonth = 12;
            prevYear--;
        }

        int startDay = Math.Min(closingDay + 1, DateTime.DaysInMonth(prevYear, prevMonth));
        var periodStart = new DateTime(prevYear, prevMonth, startDay, 0, 0, 0, DateTimeKind.Utc);

        int endDay = Math.Min(closingDay, DateTime.DaysInMonth(year, month));
        var periodEnd = new DateTime(year, month, endDay, 23, 59, 59, 999, DateTimeKind.Utc);

        return (periodStart, periodEnd);
    }
}
