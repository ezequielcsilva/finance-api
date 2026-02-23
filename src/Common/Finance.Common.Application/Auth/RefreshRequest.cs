using System.Text.Json.Serialization;

namespace Finance.Common.Application.Auth;

public sealed record RefreshRequest(
    [property: JsonPropertyName("refresh_token")] string RefreshToken);
