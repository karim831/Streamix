using System.Text.Json.Serialization;
using Application.Shared.Contracts.Handlers;

namespace Application.Handlers.Auth.Shared.Responses;

public record AuthenticatedResponse(
    string FirstName,
    string LastName,
    string Email,
    string AccessToken,
    DateTimeOffset AccessTokenExpiresAt,

    [property: JsonIgnore]
    string SessionToken,

    [property: JsonIgnore]
    DateTimeOffset? SessionTokenExpiresAt);