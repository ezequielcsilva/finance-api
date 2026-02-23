namespace Finance.Common.Application.Auth;

/// <summary>
/// Resultado da operação de logout.
/// </summary>
public sealed record LogoutResult(int StatusCode, object Body);
