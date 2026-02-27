using Finance.Modules.Ledgers.Application.Accounts.GetAccounts;
using FluentAssertions;
using Xunit;

namespace Finance.Modules.Ledgers.UnitTests.Accounts;

public sealed class BillingCycleCalculatorTests
{
    /// <summary>
    /// Regressão: parcelas planejadas usam planned_date = dueDay (ex: 20/mar).
    /// O ciclo DEVE incluir o dueDay para que currentBill capture essas parcelas.
    /// Antes da correção: cycleEnd = closingDay (13/mar) → parcelas em 20/mar ficavam fora → currentBill = 0.
    /// Após correção: cycleEnd = dueDay (20/mar) → parcelas em 20/mar incluídas → currentBill correto.
    /// </summary>
    [Fact]
    public void Compute_Dia27Fev_Closing13_Due20_FaturaMarco_DeveriaIncluirDueDayNoCiclo()
    {
        var today = new DateOnly(2026, 2, 27);
        int closingDay = 13;
        int dueDay = 20;

        var (dueDate, cycleStart, cycleEnd) = BillingCycleCalculator.Compute(today, closingDay, dueDay);

        dueDate.Should().Be(new DateOnly(2026, 3, 20));
        cycleStart.Should().Be(new DateOnly(2026, 2, 14));
        cycleEnd.Should().Be(new DateOnly(2026, 3, 20)); // Crítico: inclui 20/mar para parcelas com planned_date nesse dia
    }

    [Fact]
    public void Compute_Dia15Fev_Closing13_Due20_FaturaFev_DeveriaRetornarCicloCorreto()
    {
        var today = new DateOnly(2026, 2, 15);
        int closingDay = 13;
        int dueDay = 20;

        var (dueDate, cycleStart, cycleEnd) = BillingCycleCalculator.Compute(today, closingDay, dueDay);

        dueDate.Should().Be(new DateOnly(2026, 2, 20));
        cycleStart.Should().Be(new DateOnly(2026, 1, 14));
        cycleEnd.Should().Be(new DateOnly(2026, 2, 20));
    }

    [Fact]
    public void Compute_Dia21Fev_Closing13_Due20_ProximaFaturaMarco()
    {
        // Dia 21 > dueDay 20, próxima fatura é março
        var today = new DateOnly(2026, 2, 21);
        int closingDay = 13;
        int dueDay = 20;

        var (dueDate, cycleStart, cycleEnd) = BillingCycleCalculator.Compute(today, closingDay, dueDay);

        dueDate.Should().Be(new DateOnly(2026, 3, 20));
        cycleStart.Should().Be(new DateOnly(2026, 2, 14));
        cycleEnd.Should().Be(new DateOnly(2026, 3, 20));
    }

    [Fact]
    public void Compute_Dezembro_ProximaFaturaJaneiroProximoAno()
    {
        var today = new DateOnly(2026, 12, 25);
        int closingDay = 13;
        int dueDay = 20;

        var (dueDate, cycleStart, cycleEnd) = BillingCycleCalculator.Compute(today, closingDay, dueDay);

        dueDate.Should().Be(new DateOnly(2027, 1, 20));
        cycleStart.Should().Be(new DateOnly(2026, 12, 14));
        cycleEnd.Should().Be(new DateOnly(2027, 1, 20));
    }

    [Fact]
    public void Compute_Fevereiro_CycleStartDia14()
    {
        // closingDay 13 → cycleStart = dia 14 do mês anterior
        var today = new DateOnly(2026, 3, 10);
        int closingDay = 13;
        int dueDay = 20;

        var (_, cycleStart, cycleEnd) = BillingCycleCalculator.Compute(today, closingDay, dueDay);

        cycleStart.Should().Be(new DateOnly(2026, 2, 14));
        cycleEnd.Should().Be(new DateOnly(2026, 3, 20));
    }

    [Fact]
    public void Compute_FevereiroCom28Dias_CycleStartDia14()
    {
        var today = new DateOnly(2026, 3, 15);
        int closingDay = 31; // Fevereiro tem 28 dias, c+1=32 → clamp para 28
        int dueDay = 20;

        var (_, cycleStart, _) = BillingCycleCalculator.Compute(today, closingDay, dueDay);

        cycleStart.Should().Be(new DateOnly(2026, 2, 28)); // Feb 2026 tem 28 dias
    }
}
