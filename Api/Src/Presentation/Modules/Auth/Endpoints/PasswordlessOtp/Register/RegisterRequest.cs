using Application.Handlers.Auth.PasswordlessOtp.Register;

namespace Presentation.Modules.Auth.Endpoints.PasswordlessOtp.Register;

public sealed record RegisterRequest(
    string FirstName,
    string LastName,
    string Email,
    string OtpCode,
    bool RememberMe)
{
    public static implicit operator RegisterCommand(RegisterRequest request) =>
        new RegisterCommand(
            FirstName: request.FirstName,
            LastName: request.LastName,
            Email: request.Email,
            OtpCode: request.OtpCode,
            RememberMe: request.RememberMe);
}