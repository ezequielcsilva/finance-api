using System.Text.Json;

namespace Finance.Modules.Ledger.Application.FinancialInsights;

public static class FinancialRulesEngine
{
    public static IReadOnlyList<AlertDraft> Evaluate(FinancialSnapshot snapshot)
    {
        var alerts = new List<AlertDraft>();

        EvaluateProjectedNegativeCash(snapshot, alerts);
        EvaluateBillsCluster(snapshot, alerts);
        EvaluateCardUtilizationHigh(snapshot, alerts);
        EvaluateGoalOvercommit(snapshot, alerts);

        return alerts;
    }

    private static void EvaluateProjectedNegativeCash(FinancialSnapshot snapshot, List<AlertDraft> alerts)
    {
        if (snapshot.ProjectedFreeCash30d >= 0) return;

        var data = JsonSerializer.Serialize(new
        {
            projectedFreeCash30d = Math.Round(snapshot.ProjectedFreeCash30d, 2),
            totalBalance = Math.Round(snapshot.TotalBalance, 2),
            obligations30d = Math.Round(snapshot.Obligations30d, 2)
        });

        alerts.Add(new AlertDraft(
            Severity: "Critical",
            Code: "ProjectedNegativeCash",
            MessageTemplateKey: "Alerts.ProjectedNegativeCash",
            Data: data,
            SuggestedActions: [
                new SuggestedActionDraft("ReviewBills", "Alerts.ReviewBillsAction", null),
                new SuggestedActionDraft("GenerateMonth", "Alerts.GenerateMonthAction", "/planned-transactions/generate"),
                new SuggestedActionDraft("DelayTransfer", "Alerts.DelayTransferAction", null)
            ]));
    }

    private static void EvaluateBillsCluster(FinancialSnapshot snapshot, List<AlertDraft> alerts)
    {
        if (snapshot.Obligations30d <= 0) return;

        var bills15To20 = snapshot.PlannedObligations30d
            .Where(o => o.PlannedDate.Day is >= 15 and <= 20)
            .Sum(o => Math.Abs(o.Amount));

        var ratio = bills15To20 / snapshot.Obligations30d;
        if (ratio < 0.35m) return;

        var data = JsonSerializer.Serialize(new
        {
            billsCluster15To20 = Math.Round(bills15To20, 2),
            obligations30d = Math.Round(snapshot.Obligations30d, 2),
            ratioPct = Math.Round(ratio * 100, 1)
        });

        alerts.Add(new AlertDraft(
            Severity: "Warn",
            Code: "BillsCluster",
            MessageTemplateKey: "Alerts.BillsCluster",
            Data: data,
            SuggestedActions: [
                new SuggestedActionDraft("SpreadBills", "Alerts.SpreadBillsAction", null),
                new SuggestedActionDraft("BuildReserve", "Alerts.BuildReserveAction", null)
            ]));
    }

    private static void EvaluateCardUtilizationHigh(FinancialSnapshot snapshot, List<AlertDraft> alerts)
    {
        foreach (var card in snapshot.CreditCards)
        {
            if (card.CreditLimit is null or <= 0) continue;

            var utilization = card.CurrentBalance / card.CreditLimit.Value;
            if (utilization < 0.8m) continue;

            var data = JsonSerializer.Serialize(new
            {
                accountId = card.AccountId,
                name = card.Name,
                creditLimit = Math.Round(card.CreditLimit!.Value, 2),
                currentBalance = Math.Round(card.CurrentBalance, 2),
                utilizationPct = Math.Round(utilization * 100, 1)
            });

            alerts.Add(new AlertDraft(
                Severity: utilization >= 0.95m ? "Critical" : "Warn",
                Code: "CardUtilizationHigh",
                MessageTemplateKey: "Alerts.CardUtilizationHigh",
                Data: data,
                SuggestedActions: [
                    new SuggestedActionDraft("PayCardEarly", "Alerts.PayCardEarlyAction", null),
                    new SuggestedActionDraft("IncreaseLimit", "Alerts.IncreaseLimitAction", null)
                ]));
        }
    }

    private static void EvaluateGoalOvercommit(FinancialSnapshot snapshot, List<AlertDraft> alerts)
    {
        var goalsContribution = snapshot.Goals
            .Where(g => g.IsActive)
            .Sum(g => g.MonthlyContribution);

        if (goalsContribution <= 0) return;

        var availableAfterObligations = snapshot.TotalBalance - snapshot.Obligations30d;
        if (availableAfterObligations <= 0) return;

        var commitmentRatio = goalsContribution / availableAfterObligations;
        if (commitmentRatio <= 0.5m) return;

        var data = JsonSerializer.Serialize(new
        {
            monthlyGoalContribution = Math.Round(goalsContribution, 2),
            availableAfterObligations = Math.Round(availableAfterObligations, 2),
            ratioPct = Math.Round(commitmentRatio * 100, 1),
            goalCount = snapshot.Goals.Count(g => g.IsActive)
        });

        alerts.Add(new AlertDraft(
            Severity: commitmentRatio >= 0.8m ? "Critical" : "Warn",
            Code: "GoalOvercommit",
            MessageTemplateKey: "Alerts.GoalOvercommit",
            Data: data,
            SuggestedActions: [
                new SuggestedActionDraft("ReviewGoals", "Alerts.ReviewGoalsAction", "/goals"),
                new SuggestedActionDraft("ReduceContribution", "Alerts.ReduceContributionAction", null)
            ]));
    }
}
