using Application.Handlers.Auth.CreateOtp.CreateEmailOtp;
using FluentValidation;

namespace Application.Modules.Auth.CreateOtp.CreateEmailOtp;

public class CreateEmailOtpCommandValidator : AbstractValidator<CreateEmailOtpCommand>
{
    public CreateEmailOtpCommandValidator()
    {
        RuleFor(o => o.Email)
            .NotEmpty()
            .WithMessage("Email is required.")
            .EmailAddress()
            .WithMessage("Email address is not valid.");
    }
}