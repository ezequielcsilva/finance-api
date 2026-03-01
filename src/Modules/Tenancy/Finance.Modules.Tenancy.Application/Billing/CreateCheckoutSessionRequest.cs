using System.Diagnostics.CodeAnalysis;

namespace Finance.Modules.Tenancy.Application.Billing;

/// <summary>
/// Request para criar sessão de checkout. PlanCode é validado no backend.
/// </summary>
[SuppressMessage("Design", "CA1054", Justification = "URLs as string for JSON/Stripe API compatibility")]
public sealed record CreateCheckoutSessionRequest(
    Guid TenantId,
    string PlanCode,
    string SuccessUrl,
    string CancelUrl,
    string? CustomerEmail = null);
