using System.Text.Json.Serialization;

namespace Finance.Common.Application.Auth;

public sealed record ForgotPasswordRequest(
    [property: JsonPropertyName("email")] string Email);
