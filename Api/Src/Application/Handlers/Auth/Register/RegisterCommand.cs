using Application.Shared.Contracts.Handlers;

namespace Application.Handlers.Auth.Register;
public sealed record RegisterCommand(
    string FirstName,
    string LasName,
    string Email, 
    string Password,
    string OtpCode,
    bool RememberMe): Command;