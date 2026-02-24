namespace Finance.Common.Application.Auth;

public sealed record RegisterRequest(
    string Email,
    string Password,
    string? FirstName = null,
    string? LastName = null);
