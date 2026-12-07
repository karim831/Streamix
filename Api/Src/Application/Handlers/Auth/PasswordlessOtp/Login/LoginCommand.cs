using Application.Shared.Contracts.Handlers;

namespace Application.Handlers.Auth.PasswordlessOtp.Login;

public sealed record LoginCommand(
    string Email, 
    string OtpCode,
    bool RememberMe) : Command;