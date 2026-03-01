using System.Diagnostics.CodeAnalysis;

namespace Finance.Modules.Tenancy.Application.Billing;

/// <summary>
/// Resultado da criação de sessão de checkout. O frontend redireciona o usuário para CheckoutUrl.
/// </summary>
[SuppressMessage("Design", "CA1054", Justification = "URL as string for JSON serialization")]
public sealed record CheckoutSessionResult(
    string CheckoutUrl,
    string SessionId);
