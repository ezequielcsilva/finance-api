namespace Finance.Common.Application.Auth;

public sealed record LoginRequest(
    string Username,
    string Password);
