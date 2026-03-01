using Finance.Common.Domain;

namespace Finance.Modules.Tenancy.Application.Billing;

/// <summary>
/// Abstração para criar sessão de checkout de upgrade de plano.
/// Implementações: Stripe, Mercado Pago, etc. Trocar provedor = trocar implementação no DI.
/// </summary>
public interface IBillingCheckoutService
{
    /// <summary>
    /// Cria sessão de checkout. O preço é sempre resolvido no backend a partir do planCode (nunca confiar no frontend).
    /// </summary>
    Task<Result<CheckoutSessionResult>> CreateSessionAsync(
        CreateCheckoutSessionRequest request,
        CancellationToken cancellationToken = default);
}
