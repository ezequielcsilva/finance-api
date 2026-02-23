using System.Diagnostics.CodeAnalysis;

namespace Finance.Common.Application.Auth;

[SuppressMessage("Design", "CA1054:URI-like parameters should not be strings", Justification = "OAuth2 redirect_uri is sent as string to identity provider")]
public sealed record ExchangeAuthCodeRequest(
    string Code,
    string RedirectUri,
    string? CodeVerifier);
