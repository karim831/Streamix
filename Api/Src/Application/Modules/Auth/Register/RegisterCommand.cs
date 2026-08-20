using Application.Shared.Contracts.Cqrs;

namespace Application.Modules.Auth.Register;
public sealed record RegisterCommand(
    string FirstName,
    string LasName,
    string Email, 
    string Password): Command;