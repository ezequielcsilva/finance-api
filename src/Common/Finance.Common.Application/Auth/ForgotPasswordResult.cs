namespace Finance.Common.Application.Auth;

/// <summary>
/// Resultado da solicitação de reset de senha.
/// </summary>
public sealed record ForgotPasswordResult(int StatusCode, object Body);
