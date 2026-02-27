namespace Finance.Modules.Ledgers.Application.Accounts.GetAccounts;

/// <summary>
/// Calcula o ciclo de faturamento para cartão de crédito.
/// Regra: fechamento dia X, vencimento dia Y.
/// Ciclo = (X+1) do mês anterior até Y do mês da fatura (inclui o dia do vencimento).
/// Inclui até dueDay porque as parcelas planejadas usam planned_date = dueDay do mês;
/// uma parcela "da fatura de março" tem planned_date = 20/mar e deve constar nessa fatura.
/// </summary>
public static class BillingCycleCalculator
{
    public static (DateOnly DueDate, DateOnly CycleStart, DateOnly CycleEnd) Compute(
        DateOnly today,
        int closingDay,
        int dueDay)
    {
        int c = Math.Clamp(closingDay, 1, 31);
        int d = Math.Clamp(dueDay, 1, 31);

        int year = today.Year;
        int month = today.Month;
        if (today.Day > d)
        {
            month++;
            if (month > 12)
            {
                month = 1;
                year++;
            }
        }

        int day = Math.Min(d, DateTime.DaysInMonth(year, month));
        var dueDate = new DateOnly(year, month, day);

        // Ciclo termina no dueDay (não no closingDay) para incluir parcelas com planned_date no dia do vencimento.
        int cycleEndYear = year;
        int cycleEndMonth = month;
        int cycleEndDay = Math.Min(d, DateTime.DaysInMonth(year, month));
        var cycleEnd = new DateOnly(cycleEndYear, cycleEndMonth, cycleEndDay);

        int cycleStartMonth = month - 1;
        int cycleStartYear = year;
        if (cycleStartMonth < 1)
        {
            cycleStartMonth = 12;
            cycleStartYear--;
        }

        int cycleStartDay = Math.Min(c + 1, DateTime.DaysInMonth(cycleStartYear, cycleStartMonth));
        var cycleStart = new DateOnly(cycleStartYear, cycleStartMonth, cycleStartDay);

        return (dueDate, cycleStart, cycleEnd);
    }
}
