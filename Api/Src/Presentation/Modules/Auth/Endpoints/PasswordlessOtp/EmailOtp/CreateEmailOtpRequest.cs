using Application.Handlers.Auth.PasswordlessOtp.CreateOtp.CreateEmailOtp;

namespace Presentation.Modules.Auth.Endpoints.PasswordlessOtp.EmailOtp;

public sealed record CreateEmailOtpRequest(string Email)
{
    public static implicit operator CreateEmailOtpCommand(CreateEmailOtpRequest request) =>
        new CreateEmailOtpCommand(request.Email);
}