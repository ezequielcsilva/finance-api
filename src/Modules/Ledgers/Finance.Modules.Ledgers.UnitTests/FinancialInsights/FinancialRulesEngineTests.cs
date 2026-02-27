using Finance.Modules.Ledgers.Application.FinancialInsights;
using FluentAssertions;
using Xunit;

namespace Finance.Modules.Ledgers.UnitTests.FinancialInsights;

public sealed class FinancialRulesEngineTests
{
    [Fact]
    public void Evaluate_ProjectedNegativeCash_ReturnsCriticalAlert()
    {
        var snapshot = new FinancialSnapshot(
            TenantId: Guid.NewGuid(),
            TotalBalance: 1000m,
            MonthlyIncome: 0m,
            TotalBalanceProjected: -1000m,
            PlannedIncomes30d: 0m,
            Obligations30d: 2000m,
            Obligations60d: 3000m,
            Obligations90d: 4000m,
            ProjectedFreeCash30d: -1000m,
            MonthlyCommitment: 1500m,
            PreviousMonthlyCommitment: 1500m,
            LedgerBalances: [],
            PlannedObligations30d: [],
            Bills: [],
            CreditCards: [],
            Goals: []);

        var alerts = FinancialRulesEngine.Evaluate(snapshot);

        var negativeAlert = alerts.Single(a => a.Code == "ProjectedNegativeCash");
        negativeAlert.Severity.Should().Be("Critical");
        negativeAlert.MessageTemplateKey.Should().Be("Alerts.ProjectedNegativeCash");
    }

    [Fact]
    public void Evaluate_ProjectedPositive_NoProjectedNegativeAlert()
    {
        var snapshot = new FinancialSnapshot(
            TenantId: Guid.NewGuid(),
            TotalBalance: 5000m,
            MonthlyIncome: 0m,
            TotalBalanceProjected: 3000m,
            PlannedIncomes30d: 0m,
            Obligations30d: 2000m,
            Obligations60d: 3000m,
            Obligations90d: 4000m,
            ProjectedFreeCash30d: 1000m,
            MonthlyCommitment: 1500m,
            PreviousMonthlyCommitment: 1500m,
            LedgerBalances: [],
            PlannedObligations30d: [],
            Bills: [],
            CreditCards: [],
            Goals: []);

        var alerts = FinancialRulesEngine.Evaluate(snapshot);

        alerts.Should().NotContain(a => a.Code == "ProjectedNegativeCash");
    }

    [Fact]
    public void Evaluate_CardUtilizationHigh_ReturnsAlert()
    {
        var snapshot = new FinancialSnapshot(
            TenantId: Guid.NewGuid(),
            TotalBalance: 10000m,
            MonthlyIncome: 0m,
            TotalBalanceProjected: 10000m,
            PlannedIncomes30d: 0m,
            Obligations30d: 0m,
            Obligations60d: 0m,
            Obligations90d: 0m,
            ProjectedFreeCash30d: 10000m,
            MonthlyCommitment: 0m,
            PreviousMonthlyCommitment: 0m,
            LedgerBalances: [],
            PlannedObligations30d: [],
            Bills: [],
            CreditCards:
            [
                new CardInfoDto(Guid.NewGuid(), "Cartão X", 5000m, 4500m, 15, 20)
            ],
            Goals: []);

        var alerts = FinancialRulesEngine.Evaluate(snapshot);

        var cardAlert = alerts.Single(a => a.Code == "CardUtilizationHigh");
        cardAlert.Severity.Should().Be("Warn");
    }
}
