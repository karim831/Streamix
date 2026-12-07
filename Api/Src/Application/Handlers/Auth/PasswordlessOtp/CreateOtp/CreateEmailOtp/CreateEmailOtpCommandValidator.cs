using FluentValidation;

namespace Application.Handlers.Auth.PasswordlessOtp.CreateOtp.CreateEmailOtp;

public class CreateEmailOtpCommandValidator : AbstractValidator<CreateEmailOtpCommand>
{
    public CreateEmailOtpCommandValidator()
    {
        RuleFor(o => o.Email)
            .NotEmpty()
            .EmailAddress();
    }
}