using ChatApp.Application.Features.AppUsers.Commands.Models;
using FluentValidation;

namespace ChatApp.Application.Features.AppUsers.Commands.Validatiors
{
    public class UpdateProfileValidator : AbstractValidator<UpdateProfileCommand>
    {
        #region Constructors
        public UpdateProfileValidator()
        {
            ApplyValidationsRules();
            ApplyCustomValidationsRules();
        }
        #endregion

        #region Functions
        private void ApplyValidationsRules()
        {
            RuleFor(x => x.FullName)
                .NotEmpty().WithMessage("Full name must not be empty")
                .NotNull().WithMessage("Full name must not be null")
                .MaximumLength(50).WithMessage("Full name must not exceed 50 characters");

            RuleFor(x => x.PhoneNumber)
                .NotEmpty().WithMessage("Phone number must not be empty")
                .NotNull().WithMessage("Phone number must not be null")
                .Matches(@"^\+?\d{10,15}$")
                .WithMessage("Invalid phone number format (must be 10–15 digits, optionally starting with +)");
        }

        private void ApplyCustomValidationsRules()
        {

        }
        #endregion
    }
}
