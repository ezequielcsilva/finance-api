namespace Finance.Common.Application.Auth;

/// <summary>
/// Resultado da troca de código OAuth2 por token.
/// Preserva status HTTP e corpo da resposta para repassar ao cliente.
/// </summary>
public sealed record TokenExchangeResult(int StatusCode, object Body);
