using Finance.Common.Application.Messaging;
using Finance.Common.Domain;
using Finance.Modules.Tenancy.Application.Abstractions.Data;
using Finance.Modules.Tenancy.Domain.Plans;

namespace Finance.Modules.Tenancy.Application.Plans.CreatePlan;

internal sealed class CreatePlanHandler(
    IPlanRepository planRepository,
    IUnitOfWork unitOfWork) : ICommandHandler<CreatePlanCommand, Guid>
{
    public async Task<Result<Guid>> Handle(CreatePlanCommand request, CancellationToken cancellationToken)
    {
        string code = request.Code.Trim().ToUpperInvariant().Replace(" ", "_");
        if (string.IsNullOrEmpty(code))
        {
            return Result.Failure<Guid>(Error.Validation("Plan.InvalidCode", "Código do plano é obrigatório."));
        }

        Plan? existing = await planRepository.GetByCodeAsync(code, cancellationToken);
        if (existing is not null)
        {
            return Result.Failure<Guid>(Error.Validation("Plan.CodeExists", $"Já existe um plano com código '{code}'."));
        }

        var id = Guid.NewGuid();
        var plan = Plan.Create(
            id,
            code,
            request.Name.Trim(),
            request.IsActive,
            request.SortOrder,
            string.IsNullOrWhiteSpace(request.StripeProductId) ? null : request.StripeProductId.Trim(),
            string.IsNullOrWhiteSpace(request.StripePriceId) ? null : request.StripePriceId.Trim());

        var entitlements = PlanEntitlements.Create(
            id,
            request.MaxPfLedgers,
            request.MaxBusinessLedgers,
            request.MaxAccounts,
            request.MaxCards,
            request.MaxTransactionsPerMonth,
            request.MaxBusinessTransactionsPerMonth,
            request.FeaturePjReportingEnabled,
            request.FeatureAttachmentsEnabled,
            request.FeatureImportEnabled,
            request.FeatureWebhooksEnabled,
            request.FeatureAdvancedProjectionEnabled,
            request.FeatureBusinessLedgerEnabled,
            request.FeatureFullPjEnabled);

        await planRepository.AddAsync(plan, entitlements, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(id);
    }
}
