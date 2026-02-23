namespace Finance.Common.Application.Auth;

/// <summary>
/// Serviço de solicitação de reset de senha.
/// Envia email via Keycloak (execute-actions-email) para o usuário redefinir a senha.
/// </summary>
public interface IForgotPasswordService
{
    /// <summary>
    /// Solicita envio de email de reset de senha para o endereço informado.
    /// Por segurança, sempre retorna sucesso (não revela se o email existe ou não).
    /// </summary>
    Task<ForgotPasswordResult> RequestAsync(ForgotPasswordRequest request, CancellationToken cancellationToken = default);
}
