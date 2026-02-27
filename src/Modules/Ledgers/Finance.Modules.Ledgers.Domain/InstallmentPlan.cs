using Finance.Common.Domain;
using Finance.Modules.Ledgers.Domain.InstallmentPlans;

namespace Finance.Modules.Ledgers.Domain;

/// <summary>
/// Compra parcelada com agenda para geração mensal de previsões.
/// </summary>
public sealed class InstallmentPlan : Entity, ITenantEntity
{
    private InstallmentPlan()
    {
    }

    private InstallmentPlan(
        Guid id,
        Guid tenantId,
        Guid ledgerId,
        Guid accountId,
        InstallmentPlanKind kind,
        string description,
        Guid? categoryId,
        decimal totalAmount,
        int installmentCount,
        DateOnly purchaseDate,
        DateOnly firstInstallmentDate,
        DateTime createdAtUtc)
    {
        Id = id;
        TenantId = tenantId;
        LedgerId = ledgerId;
        AccountId = accountId;
        Kind = kind;
        Description = description;
        CategoryId = categoryId;
        TotalAmount = totalAmount;
        InstallmentCount = installmentCount;
        PurchaseDate = purchaseDate;
        FirstInstallmentDate = firstInstallmentDate;
        CreatedAtUtc = createdAtUtc;
    }

    public Guid Id { get; private set; }

    public Guid TenantId { get; private set; }

    public Guid LedgerId { get; private set; }

    public Guid AccountId { get; private set; }

    public InstallmentPlanKind Kind { get; private set; }

    public string Description { get; private set; } = string.Empty;

    public Guid? CategoryId { get; private set; }

    public decimal TotalAmount { get; private set; }

    public int InstallmentCount { get; private set; }

    public DateOnly PurchaseDate { get; private set; }

    public DateOnly FirstInstallmentDate { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    public static InstallmentPlan Create(
        Guid tenantId,
        Guid ledgerId,
        Guid accountId,
        InstallmentPlanKind kind,
        string description,
        Guid? categoryId,
        decimal totalAmount,
        int installmentCount,
        DateOnly purchaseDate,
        DateOnly firstInstallmentDate)
    {
        var plan = new InstallmentPlan(
            Guid.NewGuid(),
            tenantId,
            ledgerId,
            accountId,
            kind,
            description,
            categoryId,
            totalAmount,
            installmentCount,
            purchaseDate,
            firstInstallmentDate,
            DateTime.UtcNow);
        plan.Raise(new InstallmentPlanCreatedDomainEvent(plan.Id, plan.TenantId));
        return plan;
    }

    public bool IsActiveForMonth(int year, int month)
    {
        int installmentNumber = GetInstallmentNumberForMonth(year, month);
        return installmentNumber >= 1 && installmentNumber <= InstallmentCount;
    }

    public decimal GetInstallmentAmountForMonth(int year, int month)
    {
        int installmentNumber = GetInstallmentNumberForMonth(year, month);
        if (installmentNumber < 1 || installmentNumber > InstallmentCount)
        {
            throw new InvalidOperationException("The installment plan is not active for the requested month.");
        }

        decimal regularInstallment = Math.Round(TotalAmount / InstallmentCount, 2, MidpointRounding.AwayFromZero);
        if (installmentNumber < InstallmentCount)
        {
            return regularInstallment;
        }

        return TotalAmount - regularInstallment * (InstallmentCount - 1);
    }

    public DateOnly GetInstallmentDateForMonth(int year, int month)
    {
        if (!IsActiveForMonth(year, month))
        {
            throw new InvalidOperationException("The installment plan is not active for the requested month.");
        }

        int day = Math.Min(FirstInstallmentDate.Day, DateTime.DaysInMonth(year, month));
        return new DateOnly(year, month, day);
    }

    public int GetInstallmentNumberForMonth(int year, int month)
    {
        return (year - FirstInstallmentDate.Year) * 12 + (month - FirstInstallmentDate.Month) + 1;
    }

    /// <summary>
    /// Saldo remanescente do plano considerando o total já quitado.
    /// </summary>
    public decimal GetRemainingBalance(decimal totalSettledNetAmount)
    {
        decimal remaining = TotalAmount - totalSettledNetAmount;
        return Math.Max(0, remaining);
    }

    /// <summary>
    /// Indica se o plano está totalmente quitado.
    /// </summary>
    public bool IsFullySettled(decimal totalSettledNetAmount)
    {
        return totalSettledNetAmount >= TotalAmount;
    }

    /// <summary>
    /// Valor esperado de uma parcela regular (não a última).
    /// </summary>
    public decimal GetRegularInstallmentAmount()
    {
        return Math.Round(TotalAmount / InstallmentCount, 2, MidpointRounding.AwayFromZero);
    }

    /// <summary>
    /// Atualiza os campos editáveis do plano. AccountId e Kind são imutáveis após criação.
    /// Após o update, o handler levanta InstallmentPlanUpdatedDomainEvent; o outbox/Worker processa e regenera
    /// as planned_transactions (remove parcelas pendentes e recria conforme o novo plano).
    /// </summary>
    public void Update(
        string? description = null,
        Guid? categoryId = null,
        decimal? totalAmount = null,
        int? installmentCount = null,
        DateOnly? purchaseDate = null,
        DateOnly? firstInstallmentDate = null)
    {
        if (description is not null)
        {
            Description = description;
        }

        if (categoryId.HasValue)
        {
            CategoryId = categoryId.Value;
        }

        if (totalAmount.HasValue)
        {
            TotalAmount = totalAmount.Value;
        }

        if (installmentCount.HasValue)
        {
            InstallmentCount = installmentCount.Value;
        }

        if (purchaseDate.HasValue)
        {
            PurchaseDate = purchaseDate.Value;
        }

        if (firstInstallmentDate.HasValue)
        {
            FirstInstallmentDate = firstInstallmentDate.Value;
        }

        Raise(new InstallmentPlanUpdatedDomainEvent(Id, TenantId));
    }
}
