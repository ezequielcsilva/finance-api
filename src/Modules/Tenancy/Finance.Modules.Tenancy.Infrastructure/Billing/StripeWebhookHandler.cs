using Finance.Common.Domain;
using Finance.Modules.Tenancy.Application.Abstractions.Data;
using Finance.Modules.Tenancy.Application.Billing;
using Finance.Modules.Tenancy.Domain.Plans;
using Finance.Modules.Tenancy.Domain.Subscriptions;
using Plan = Finance.Modules.Tenancy.Domain.Plans.Plan;
using Subscription = Finance.Modules.Tenancy.Domain.Subscriptions.Subscription;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Stripe;

namespace Finance.Modules.Tenancy.Infrastructure.Billing;

/// <summary>
/// Handler de webhooks Stripe. Verifica assinatura, processa idempotente, atualiza subscription.
/// </summary>
internal sealed class StripeWebhookHandler : IBillingWebhookHandler
{
    public string ProviderKey => "stripe";

    private readonly StripeOptions _options;
    private readonly ISubscriptionRepository _subscriptionRepository;
    private readonly IPlanRepository _planRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IBillingWebhookEventRepository _webhookEventRepository;
    private readonly ILogger<StripeWebhookHandler> _logger;

    public StripeWebhookHandler(
        IOptions<StripeOptions> options,
        ISubscriptionRepository subscriptionRepository,
        IPlanRepository planRepository,
        IUnitOfWork unitOfWork,
        IBillingWebhookEventRepository webhookEventRepository,
        ILogger<StripeWebhookHandler> logger)
    {
        _options = options.Value;
        _subscriptionRepository = subscriptionRepository;
        _planRepository = planRepository;
        _unitOfWork = unitOfWork;
        _webhookEventRepository = webhookEventRepository;
        _logger = logger;
    }

    public async Task<Result> HandleAsync(
        Stream rawBody,
        IReadOnlyDictionary<string, string> headers,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(_options.WebhookSecret))
        {
            return Result.Failure(Error.Failure("Billing.WebhookConfig", "Stripe webhook secret not configured."));
        }

        if (!headers.TryGetValue("Stripe-Signature", out string? signature) || string.IsNullOrWhiteSpace(signature))
        {
            return Result.Failure(Error.Validation("Billing.MissingSignature", "Stripe-Signature header is required."));
        }

        using var reader = new StreamReader(rawBody);
        string payload = await reader.ReadToEndAsync(cancellationToken);

        Event? stripeEvent;
        try
        {
            stripeEvent = EventUtility.ConstructEvent(payload, signature, _options.WebhookSecret);
        }
        catch (StripeException ex)
        {
            _logger.LogWarning(ex, "Stripe webhook signature verification failed");
            return Result.Failure(Error.Validation("Billing.InvalidSignature", "Webhook signature verification failed."));
        }

        bool isNew = await _webhookEventRepository.TryMarkProcessedAsync(ProviderKey, stripeEvent.Id, cancellationToken);
        if (!isNew)
        {
            _logger.LogDebug("Stripe event {EventId} already processed, skipping", stripeEvent.Id);
            return Result.Success();
        }

        Result result = stripeEvent.Type switch
        {
            "checkout.session.completed" => await HandleCheckoutCompletedAsync(stripeEvent, cancellationToken),
            "customer.subscription.updated" => await HandleSubscriptionUpdatedAsync(stripeEvent, cancellationToken),
            "customer.subscription.deleted" => await HandleSubscriptionDeletedAsync(stripeEvent, cancellationToken),
            "invoice.paid" => await HandleInvoicePaidAsync(),
            _ => Result.Success()
        };

        if (result.IsSuccess)
        {
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        return result;
    }

    private async Task<Result> HandleCheckoutCompletedAsync(Event stripeEvent, CancellationToken cancellationToken)
    {
        var session = stripeEvent.Data.Object as global::Stripe.Checkout.Session;
        if (session?.SubscriptionId is null || session.Metadata is null)
        {
            return Result.Success();
        }

        if (!session.Metadata.TryGetValue("tenant_id", out string? tenantIdStr) || !Guid.TryParse(tenantIdStr, out Guid tenantId))
        {
            _logger.LogWarning("Checkout session {SessionId} missing valid tenant_id in metadata", session.Id);
            return Result.Success();
        }

        Subscription? subscription = await _subscriptionRepository.GetActiveByTenantIdAsync(tenantId, cancellationToken);
        if (subscription is null)
        {
            _logger.LogWarning("Subscription not found for tenant {TenantId} on checkout completion", tenantId);
            return Result.Success();
        }

        var subscriptionService = new global::Stripe.SubscriptionService();
        global::Stripe.Subscription stripeSubscription = await subscriptionService.GetAsync(session.SubscriptionId, cancellationToken: cancellationToken);

        if (session.Metadata.TryGetValue("plan_code", out string? planCode) && !string.IsNullOrWhiteSpace(planCode))
        {
            Plan? plan = await _planRepository.GetByCodeAsync(planCode, cancellationToken);
            if (plan is not null)
            {
                subscription.UpgradePlan(plan.Id);
            }
        }

        subscription.UpdateFromStripe(
            stripeSubscription.CustomerId,
            stripeSubscription.Id,
            ConvertToUtc(stripeSubscription.CurrentPeriodStart),
            ConvertToUtc(stripeSubscription.CurrentPeriodEnd),
            stripeSubscription.CancelAtPeriodEnd);

        return Result.Success();
    }

    private async Task<Result> HandleSubscriptionUpdatedAsync(Event stripeEvent, CancellationToken cancellationToken)
    {
        var stripeSubscription = stripeEvent.Data.Object as global::Stripe.Subscription;
        if (stripeSubscription is null)
        {
            return Result.Success();
        }

        Subscription? subscription = await _subscriptionRepository.GetByExternalSubscriptionIdAsync(stripeSubscription.Id, cancellationToken);
        if (subscription is null)
        {
            subscription = await ResolveSubscriptionFromMetadataAsync(stripeSubscription, cancellationToken);
        }

        if (subscription is null)
        {
            _logger.LogWarning("Subscription not found for Stripe sub {StripeSubId}", stripeSubscription.Id);
            return Result.Success();
        }

        subscription.UpdateFromStripe(
            stripeSubscription.CustomerId,
            stripeSubscription.Id,
            ConvertToUtc(stripeSubscription.CurrentPeriodStart),
            ConvertToUtc(stripeSubscription.CurrentPeriodEnd),
            stripeSubscription.CancelAtPeriodEnd);

        return Result.Success();
    }

    private async Task<Result> HandleSubscriptionDeletedAsync(Event stripeEvent, CancellationToken cancellationToken)
    {
        var stripeSubscription = stripeEvent.Data.Object as global::Stripe.Subscription;
        if (stripeSubscription is null)
        {
            return Result.Success();
        }

        Subscription? subscription = await _subscriptionRepository.GetByExternalSubscriptionIdAsync(stripeSubscription.Id, cancellationToken);
        if (subscription is null)
        {
            return Result.Success();
        }

        subscription.SetStatus(SubscriptionStatus.Inactive);
        return Result.Success();
    }

    private static Task<Result> HandleInvoicePaidAsync()
    {
        return Task.FromResult(Result.Success());
    }

    private static DateTime? ConvertToUtc(DateTime dateTime)
    {
        return dateTime.Kind == DateTimeKind.Utc ? dateTime : dateTime.ToUniversalTime();
    }

    private async Task<Subscription?> ResolveSubscriptionFromMetadataAsync(global::Stripe.Subscription stripeSubscription, CancellationToken cancellationToken)
    {
        if (stripeSubscription.Metadata?.TryGetValue("tenant_id", out string? tenantIdStr) != true || !Guid.TryParse(tenantIdStr, out Guid tenantId))
        {
            return null;
        }

        return await _subscriptionRepository.GetActiveByTenantIdAsync(tenantId, cancellationToken);
    }
}
