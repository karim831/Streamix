using FluentValidation;

namespace Application.Handlers.Auth.PasswordlessOtp.Register;


internal sealed class RegisterCommandValidator
    : AbstractValidator<RegisterCommand>
{
    public RegisterCommandValidator()
    {
        RuleFor(c => c.FirstName)
            .NotEmpty();
        
        RuleFor(c => c.LastName)
            .NotEmpty();
        
        RuleFor(c => c.Email)
            .NotEmpty()
            .EmailAddress();
    }
}