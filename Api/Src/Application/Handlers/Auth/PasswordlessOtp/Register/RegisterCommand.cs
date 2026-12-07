using Application.Shared.Contracts.Handlers;

namespace Application.Handlers.Auth.PasswordlessOtp.Register;

public sealed record RegisterCommand(
    string FirstName,
    string LastName,
    string Email,
    string OtpCode,
    bool RememberMe) : Command;