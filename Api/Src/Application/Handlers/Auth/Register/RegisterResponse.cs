using System.Text.Json.Serialization;
using Application.Shared.Contracts.Handlers;

namespace Application.Handlers.Auth.Register;

public record RegisterResponse(
    string FirstName,
    string LastName,
    string Email,
    AuthenticationResponse AuthenticationResponse) : Response;


public record AuthenticationResponse(
    string AccessToken,
    DateTime AccessTokenExpiresAt,

    [property: JsonIgnore]
    string SessionToken,

    [property: JsonIgnore]
    DateTime? SessionTokenExpiresAt
);