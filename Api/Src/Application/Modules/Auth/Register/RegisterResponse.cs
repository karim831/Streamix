using Application.Shared.Contracts.Authentication.Jwt;
using Application.Shared.Contracts.Cqrs;

namespace Application.Modules.Auth.Register;

public record RegisterResponse(string FullName, string Email, JwtToken JwtToken) : Response;