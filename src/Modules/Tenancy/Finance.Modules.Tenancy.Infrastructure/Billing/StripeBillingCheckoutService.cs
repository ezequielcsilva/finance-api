using Finance.Common.Domain;
using Finance.Modules.Tenancy.Application.Billing;
using Finance.Modules.Tenancy.Application.Abstractions.Data;
using Plan = Finance.Modules.Tenancy.Domain.Plans.Plan;
using Subscription = Finance.Modules.Tenancy.Domain.Subscriptions.Subscription;
using Microsoft.Extensions.Options;
using Stripe;
using Stripe.Checkout;

namespace Finance.Modules.Tenancy.Infrastructure.Billing;

/// <summary>
/// Implementação Stripe de IBillingCheckoutService. Preço sempre resolvido no backend (anti-fraude).
/// </summary>
internal sealed class StripeBillingCheckoutService : IBillingCheckoutService
{
    private readonly StripeOptions _options;
    private readonly IPlanRepository _planRepository;
    private readonly ISubscriptionRepository _subscriptionRepository;

    public StripeBillingCheckoutService(
        IOptions<StripeOptions> options,
        IPlanRepository planRepository,
        ISubscriptionRepository subscriptionRepository)
    {
        _options = options.Value;
        _planRepository = planRepository;
        _subscriptionRepository = subscriptionRepository;
    }

    public async Task<Result<CheckoutSessionResult>> CreateSessionAsync(
        CreateCheckoutSessionRequest request,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(_options.SecretKey))
        {
            return Result.Failure<CheckoutSessionResult>(Error.Failure("Billing.Config", "Stripe not configured."));
        }

        string planCode = request.PlanCode.Trim().ToUpperInvariant().Replace(" ", "_");
        Plan? plan = await _planRepository.GetByCodeAsync(planCode, cancellationToken);
        if (plan is null || !plan.IsActive)
        {
            return Result.Failure<CheckoutSessionResult>(Error.Validation("Plan.Invalid", "Plano inválido ou inativo."));
        }

        if (string.IsNullOrWhiteSpace(plan.StripePriceId))
        {
            return Result.Failure<CheckoutSessionResult>(Error.Validation("Plan.NoPrice", "Plano não possui preço configurado para checkout."));
        }

        Subscription? subscription = await _subscriptionRepository.GetActiveByTenantIdAsync(request.TenantId, cancellationToken);
        if (subscription is null)
        {
            return Result.Failure<CheckoutSessionResult>(Error.NotFound("Subscription.NotFound", "Assinatura ativa não encontrada."));
        }

        var service = new SessionService();
        var options = new SessionCreateOptions
        {
            Mode = "subscription",
            SuccessUrl = request.SuccessUrl,
            CancelUrl = request.CancelUrl,
            CustomerEmail = request.CustomerEmail,
            Metadata = new Dictionary<string, string>
            {
                ["tenant_id"] = request.TenantId.ToString(),
                ["plan_code"] = planCode
            },
            LineItems =
            [
                new SessionLineItemOptions
                {
                    Price = plan.StripePriceId,
                    Quantity = 1
                }
            ],
            SubscriptionData = new SessionSubscriptionDataOptions
            {
                Metadata = new Dictionary<string, string>
                {
                    ["tenant_id"] = request.TenantId.ToString(),
                    ["plan_code"] = planCode
                }
            }
        };

        if (!string.IsNullOrWhiteSpace(subscription.StripeCustomerId))
        {
            options.Customer = subscription.StripeCustomerId;
            options.CustomerEmail = null;
        }

        Session session = await service.CreateAsync(options, cancellationToken: cancellationToken);

        return Result.Success(new CheckoutSessionResult(session.Url!, session.Id));
    }
}
