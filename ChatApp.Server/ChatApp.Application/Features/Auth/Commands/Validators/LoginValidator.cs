using ChatApp.Application.Features.Auth.Commands.Models;
using FluentValidation;

namespace ChatApp.Application.Features.Auth.Commands.Validators
{
    public class LoginValidator : AbstractValidator<LoginCommand>
    {
        public LoginValidator()
        {
            ApplyValidationsRules();
        }

        public void ApplyValidationsRules()
        {
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email must not be empty")
                .NotNull().WithMessage("Email must not be null")
                .EmailAddress().WithMessage("Invalid email format");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Password must not be empty")
                .NotNull().WithMessage("Password must not be null")
                .MinimumLength(6).WithMessage("Password must be at least 6 characters long");
        }
    }
}
