namespace Finance.Modules.Ledger.Application.FinancialInsights;

public static class AiAdviceTriggerEvaluator
{
    public static bool ShouldTriggerAiAdvice(
        FinancialSnapshot snapshot,
        FinancialInsightsTrigger trigger,
        decimal monthlyCommitmentIncreasePctThreshold,
        decimal billsCluster15To20RatioThreshold,
        decimal largeTransactionAmountThreshold,
        decimal? transactionAmount = null)
    {
        if (trigger == FinancialInsightsTrigger.Manual)
        {
            return true;
        }

        if (snapshot.ProjectedFreeCash30d < 0)
        {
            return true;
        }

        if (snapshot.MonthlyCommitment > 0 && snapshot.PreviousMonthlyCommitment > 0)
        {
            var increase = (snapshot.MonthlyCommitment - snapshot.PreviousMonthlyCommitment) / snapshot.PreviousMonthlyCommitment;
            if (increase * 100 >= monthlyCommitmentIncreasePctThreshold)
            {
                return true;
            }
        }

        if (snapshot.Obligations30d > 0)
        {
            var bills15To20 = snapshot.PlannedObligations30d
                .Where(o => o.PlannedDate.Day is >= 15 and <= 20)
                .Sum(o => Math.Abs(o.Amount));
            var ratio = bills15To20 / snapshot.Obligations30d * 100;
            if (ratio >= billsCluster15To20RatioThreshold)
            {
                return true;
            }
        }

        if (transactionAmount.HasValue &&
            Math.Abs(transactionAmount.Value) >= largeTransactionAmountThreshold &&
            (trigger == FinancialInsightsTrigger.LargeTransaction || trigger == FinancialInsightsTrigger.CreateTransaction))
        {
            return true;
        }

        return false;
    }
}
