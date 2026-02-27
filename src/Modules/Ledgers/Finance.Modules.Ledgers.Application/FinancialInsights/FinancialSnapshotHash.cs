using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using Finance.Common.Application.Shared;

namespace Finance.Modules.Ledgers.Application.FinancialInsights;

public static class FinancialSnapshotHash
{
    public static string Compute(FinancialSnapshot snapshot)
    {
        var parts = new List<string>
        {
            snapshot.TenantId.ToString(),
            Math.Round(snapshot.TotalBalance, 2).ToString(CultureInfo.InvariantCulture),
            Math.Round(snapshot.MonthlyIncome, 2).ToString(CultureInfo.InvariantCulture),
            Math.Round(snapshot.TotalBalanceProjected, 2).ToString(CultureInfo.InvariantCulture),
            Math.Round(snapshot.PlannedIncomes30d, 2).ToString(CultureInfo.InvariantCulture),
            Math.Round(snapshot.Obligations30d, 2).ToString(CultureInfo.InvariantCulture),
            Math.Round(snapshot.Obligations60d, 2).ToString(CultureInfo.InvariantCulture),
            Math.Round(snapshot.Obligations90d, 2).ToString(CultureInfo.InvariantCulture),
            Math.Round(snapshot.ProjectedFreeCash30d, 2).ToString(CultureInfo.InvariantCulture),
            Math.Round(snapshot.MonthlyCommitment, 2).ToString(CultureInfo.InvariantCulture),
            Math.Round(snapshot.PreviousMonthlyCommitment, 2).ToString(CultureInfo.InvariantCulture)
        };

        foreach (LedgerBalanceDto? lb in snapshot.LedgerBalances.OrderBy(x => x.LedgerId))
        {
            parts.Add($"{lb.LedgerId}:{lb.LedgerType}:{Math.Round(lb.Balance, 2).ToString(CultureInfo.InvariantCulture)}");
        }

        foreach (PlannedObligationDto? o in snapshot.PlannedObligations30d.OrderBy(x => x.PlannedDate).ThenBy(x => x.Amount))
        {
            parts.Add($"{o.PlannedDate:yyyy-MM-dd}:{Math.Round(o.Amount, 2).ToString(CultureInfo.InvariantCulture)}");
        }

        foreach (BillDueDto? b in snapshot.Bills.OrderBy(x => x.DueDay).ThenBy(x => x.Amount))
        {
            parts.Add($"{b.DueDay}:{Math.Round(b.Amount, 2).ToString(CultureInfo.InvariantCulture)}");
        }

        foreach (CardInfoDto? c in snapshot.CreditCards.OrderBy(x => x.AccountId))
        {
            parts.Add($"{c.AccountId}:{Math.Round(c.CurrentBalance, 2).ToString(CultureInfo.InvariantCulture)}:{c.CreditLimit?.ToString(CultureInfo.InvariantCulture) ?? "0"}");
        }

        foreach (GoalDto? g in snapshot.Goals.Where(x => x.IsActive).OrderBy(x => x.GoalId))
        {
            parts.Add($"{g.GoalId}:{Math.Round(g.MonthlyContribution, 2).ToString(CultureInfo.InvariantCulture)}");
        }

        string input = string.Join("|", parts);
        byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(input));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }
}
