using Finance.Modules.Cash.Domain.Recurring;
using FluentAssertions;
using Xunit;

namespace Finance.Modules.Cash.UnitTests.Recurring;

public sealed class RecurringRuleNextOccurrenceTests
{
    private static readonly Guid TenantId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    private static readonly Guid AccountId = Guid.Parse("22222222-2222-2222-2222-222222222222");

    /// <summary>
    /// 3.1 Weekly (dayOfWeek): start no futuro, mesmo dia da semana → nextOccurrenceUtc = startDateUtc
    /// </summary>
    [Fact]
    public void Create_Weekly_WhenStartIsFutureAndMatchesDayOfWeek_NextOccurrenceEqualsStart()
    {
        // 2026-03-06 é sexta-feira (DayOfWeek = 5)
        DateTime nowUtc = new DateTime(2026, 3, 1, 12, 0, 0, DateTimeKind.Utc);
        DateTime startDateUtc = new DateTime(2026, 3, 6, 0, 0, 0, DateTimeKind.Utc); // Friday

        RecurringRule rule = RecurringRule.Create(
            TenantId,
            AccountId,
            null,
            -100m,
            "Aluguel",
            RecurrenceFrequency.Weekly,
            startDateUtc,
            nowUtc,
            null,
            dayOfWeek: 5); // Friday

        rule.NextOccurrenceUtc.Should().Be(startDateUtc);
    }

    /// <summary>
    /// 3.2 Weekly: start já passou no mesmo dia → nextOccurrenceUtc = próxima semana
    /// </summary>
    [Fact]
    public void Create_Weekly_WhenStartHasPassedSameDay_NextOccurrenceIsNextWeek()
    {
        DateTime nowUtc = new DateTime(2026, 3, 6, 12, 0, 0, DateTimeKind.Utc); // Friday 12:00
        DateTime startDateUtc = new DateTime(2026, 3, 6, 0, 0, 0, DateTimeKind.Utc); // Friday 00:00

        RecurringRule rule = RecurringRule.Create(
            TenantId,
            AccountId,
            null,
            -100m,
            "Aluguel",
            RecurrenceFrequency.Weekly,
            startDateUtc,
            nowUtc,
            null,
            dayOfWeek: 5);

        rule.NextOccurrenceUtc.Should().Be(new DateTime(2026, 3, 13, 0, 0, 0, DateTimeKind.Utc));
    }

    /// <summary>
    /// 3.3 Monthly (dayOfMonth): start no futuro → nextOccurrenceUtc = startDateUtc
    /// </summary>
    [Fact]
    public void Create_Monthly_WhenStartIsFutureAndMatchesDayOfMonth_NextOccurrenceEqualsStart()
    {
        DateTime nowUtc = new DateTime(2026, 3, 1, 12, 0, 0, DateTimeKind.Utc);
        DateTime startDateUtc = new DateTime(2026, 3, 2, 0, 0, 0, DateTimeKind.Utc);

        RecurringRule rule = RecurringRule.Create(
            TenantId,
            AccountId,
            null,
            -100m,
            "Conta",
            RecurrenceFrequency.Monthly,
            startDateUtc,
            nowUtc,
            null,
            dayOfMonth: 2);

        rule.NextOccurrenceUtc.Should().Be(startDateUtc);
    }

    /// <summary>
    /// 3.4 Validação: weekly com dayOfWeek=Friday, start cai na quarta → rejeita com ArgumentException
    /// </summary>
    [Fact]
    public void Create_Weekly_WhenStartDoesNotMatchDayOfWeek_Throws()
    {
        DateTime nowUtc = new DateTime(2026, 3, 1, 12, 0, 0, DateTimeKind.Utc);
        DateTime startDateUtc = new DateTime(2026, 3, 4, 0, 0, 0, DateTimeKind.Utc); // Wednesday, não Friday

        Action act = () => RecurringRule.Create(
            TenantId,
            AccountId,
            null,
            -100m,
            "Test",
            RecurrenceFrequency.Weekly,
            startDateUtc,
            nowUtc,
            null,
            dayOfWeek: 5); // Friday

        act.Should().Throw<ArgumentException>()
            .WithMessage("*incompatible*")
            .And.ParamName.Should().Be("startDateUtc");
    }

    /// <summary>
    /// Daily: start no futuro → nextOccurrenceUtc = startDateUtc
    /// </summary>
    [Fact]
    public void Create_Daily_WhenStartIsFuture_NextOccurrenceEqualsStart()
    {
        DateTime nowUtc = new DateTime(2026, 3, 1, 12, 0, 0, DateTimeKind.Utc);
        DateTime startDateUtc = new DateTime(2026, 3, 5, 0, 0, 0, DateTimeKind.Utc);

        RecurringRule rule = RecurringRule.Create(
            TenantId,
            AccountId,
            null,
            -50m,
            "Diário",
            RecurrenceFrequency.Daily,
            startDateUtc,
            nowUtc);

        rule.NextOccurrenceUtc.Should().Be(startDateUtc);
    }

    /// <summary>
    /// GetOccurrenceDatesInRange deve incluir StartDateUtc como primeira ocorrência quando está no range
    /// </summary>
    [Fact]
    public void GetOccurrenceDatesInRange_IncludesStartDateAsFirstOccurrence()
    {
        DateTime nowUtc = new DateTime(2026, 3, 1, 12, 0, 0, DateTimeKind.Utc);
        DateTime startDateUtc = new DateTime(2026, 3, 6, 0, 0, 0, DateTimeKind.Utc); // Friday

        RecurringRule rule = RecurringRule.Create(
            TenantId,
            AccountId,
            null,
            -100m,
            "Aluguel",
            RecurrenceFrequency.Weekly,
            startDateUtc,
            nowUtc,
            null,
            dayOfWeek: 5);

        DateTime rangeStart = new DateTime(2026, 3, 1, 0, 0, 0, DateTimeKind.Utc);
        DateTime rangeEnd = new DateTime(2026, 3, 31, 23, 59, 59, DateTimeKind.Utc);

        var occurrences = rule.GetOccurrenceDatesInRange(rangeStart, rangeEnd).ToList();

        occurrences.Should().NotBeEmpty();
        occurrences[0].Should().Be(startDateUtc, "StartDateUtc deve ser a primeira ocorrência");
        occurrences.Should().Contain(startDateUtc);
    }

    /// <summary>
    /// Update com nowUtc recalcula nextOccurrence corretamente
    /// </summary>
    [Fact]
    public void Update_RecalculatesNextOccurrence()
    {
        DateTime createNow = new DateTime(2026, 3, 1, 12, 0, 0, DateTimeKind.Utc);
        DateTime startDateUtc = new DateTime(2026, 3, 6, 0, 0, 0, DateTimeKind.Utc);

        RecurringRule rule = RecurringRule.Create(
            TenantId,
            AccountId,
            null,
            -100m,
            "Test",
            RecurrenceFrequency.Weekly,
            startDateUtc,
            createNow,
            null,
            dayOfWeek: 5);

        rule.NextOccurrenceUtc.Should().Be(startDateUtc);

        // Simula update depois que a sexta 06/03 passou
        DateTime updateNow = new DateTime(2026, 3, 6, 14, 0, 0, DateTimeKind.Utc);
        rule.Update(updateNow);

        rule.NextOccurrenceUtc.Should().Be(new DateTime(2026, 3, 13, 0, 0, 0, DateTimeKind.Utc));
    }
}
