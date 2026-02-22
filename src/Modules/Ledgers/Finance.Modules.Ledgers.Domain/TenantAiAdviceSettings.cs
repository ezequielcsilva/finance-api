using Finance.Common.Domain;

namespace Finance.Modules.Ledgers.Domain;

public sealed class TenantAiAdviceSettings : Entity
{
    private TenantAiAdviceSettings()
    {
    }

    private TenantAiAdviceSettings(
        Guid id,
        Guid tenantId,
        int minHoursBetweenCalls,
        decimal monthlyCommitmentIncreasePctThreshold,
        decimal billsCluster15To20RatioThreshold,
        decimal cardUtilizationPctThreshold,
        decimal largeTransactionAmountThreshold)
    {
        Id = id;
        TenantId = tenantId;
        MinHoursBetweenCalls = minHoursBetweenCalls;
        MonthlyCommitmentIncreasePctThreshold = monthlyCommitmentIncreasePctThreshold;
        BillsCluster15To20RatioThreshold = billsCluster15To20RatioThreshold;
        CardUtilizationPctThreshold = cardUtilizationPctThreshold;
        LargeTransactionAmountThreshold = largeTransactionAmountThreshold;
    }

    public Guid Id { get; private set; }

    public Guid TenantId { get; private set; }

    public int MinHoursBetweenCalls { get; private set; }

    public decimal MonthlyCommitmentIncreasePctThreshold { get; private set; }

    public decimal BillsCluster15To20RatioThreshold { get; private set; }

    public decimal CardUtilizationPctThreshold { get; private set; }

    public decimal LargeTransactionAmountThreshold { get; private set; }

    public static TenantAiAdviceSettings Create(
        Guid tenantId,
        int minHoursBetweenCalls = 6,
        decimal monthlyCommitmentIncreasePctThreshold = 15m,
        decimal billsCluster15To20RatioThreshold = 35m,
        decimal cardUtilizationPctThreshold = 80m,
        decimal largeTransactionAmountThreshold = 2000m)
    {
        return new TenantAiAdviceSettings(
            Guid.NewGuid(),
            tenantId,
            minHoursBetweenCalls,
            monthlyCommitmentIncreasePctThreshold,
            billsCluster15To20RatioThreshold,
            cardUtilizationPctThreshold,
            largeTransactionAmountThreshold);
    }

    public void Update(
        int? minHoursBetweenCalls = null,
        decimal? monthlyCommitmentIncreasePctThreshold = null,
        decimal? billsCluster15To20RatioThreshold = null,
        decimal? cardUtilizationPctThreshold = null,
        decimal? largeTransactionAmountThreshold = null)
    {
        if (minHoursBetweenCalls.HasValue)
        {
            MinHoursBetweenCalls = minHoursBetweenCalls.Value;
        }

        if (monthlyCommitmentIncreasePctThreshold.HasValue)
        {
            MonthlyCommitmentIncreasePctThreshold = monthlyCommitmentIncreasePctThreshold.Value;
        }

        if (billsCluster15To20RatioThreshold.HasValue)
        {
            BillsCluster15To20RatioThreshold = billsCluster15To20RatioThreshold.Value;
        }

        if (cardUtilizationPctThreshold.HasValue)
        {
            CardUtilizationPctThreshold = cardUtilizationPctThreshold.Value;
        }

        if (largeTransactionAmountThreshold.HasValue)
        {
            LargeTransactionAmountThreshold = largeTransactionAmountThreshold.Value;
        }
    }
}
