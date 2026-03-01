using Finance.Common.Domain;
using Finance.Modules.Tenancy.Application.Billing;

namespace Finance.Modules.Tenancy.Infrastructure.Billing;

/// <summary>
/// Implementação nula quando nenhum provedor está configurado. Retorna erro claro.
/// </summary>
internal sealed class NullBillingCheckoutService : IBillingCheckoutService
{
    public Task<Result<CheckoutSessionResult>> CreateSessionAsync(
        CreateCheckoutSessionRequest request,
        CancellationToken cancellationToken = default)
    {
        return Task.FromResult(Result.Failure<CheckoutSessionResult>(
            Error.Failure("Billing.NotConfigured", "Billing provider (Stripe, etc.) is not configured.")));
    }
}
