namespace Finance.Common.Application.Auth;

public sealed record LogoutRequest(
    string RefreshToken);
