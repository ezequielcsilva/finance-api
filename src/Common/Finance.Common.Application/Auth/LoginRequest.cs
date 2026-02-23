using System.Text.Json.Serialization;

namespace Finance.Common.Application.Auth;

public sealed record LoginRequest(
    [property: JsonPropertyName("username")] string Username,
    [property: JsonPropertyName("password")] string Password);
