using Application.Handlers.Auth.PasswordlessOtp.Login;

namespace Presentation.Modules.Auth.Endpoints.PasswordlessOtp.Login;

public sealed record LoginRequest(
    string Email, 
    string OtpCode,
    bool RememberMe)
{
    public static implicit operator LoginCommand(LoginRequest request) =>
        new LoginCommand(
            Email: request.Email,
            OtpCode: request.OtpCode,
            RememberMe: request.RememberMe);
}