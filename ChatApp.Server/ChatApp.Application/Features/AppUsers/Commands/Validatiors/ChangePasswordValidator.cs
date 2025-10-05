using ChatApp.Application.Features.AppUsers.Commands.Models;
using FluentValidation;

namespace ChatApp.Application.Features.AppUsers.Commands.Validatiors
{
    public class ChangePasswordValidator : AbstractValidator<ChangePasswordCommand>
    {
        #region Fields

        #endregion

        #region Constructors
        public ChangePasswordValidator()
        {
            ApplyValidationsRules();
            ApplyCustomValidationsRules();
        }

        #endregion

        #region Functions
        public void ApplyValidationsRules()
        {
            RuleFor(x => x.CurrentPassword)
                .NotEmpty().WithMessage("Current password must not be empty")
                .NotNull().WithMessage("Current password must not be null");

            RuleFor(x => x.NewPassword)
                .NotEmpty().WithMessage("New password must not be empty")
                .NotNull().WithMessage("New password must not be null")
                .MinimumLength(8).WithMessage("New password must be at least 8 characters long")
                .Matches(@"[A-Z]").WithMessage("New password must contain at least one uppercase letter")
                .Matches(@"[a-z]").WithMessage("New password must contain at least one lowercase letter")
                .Matches(@"\d").WithMessage("New password must contain at least one number")
                .Matches(@"[\W_]").WithMessage("New password must contain at least one special character");

            RuleFor(x => x.ConfirmPassword)
                .NotEmpty().WithMessage("Confirm password must not be empty")
                .NotNull().WithMessage("Confirm password must not be null")
                .Equal(x => x.NewPassword).WithMessage("New password and confirm password do not match");

            RuleFor(x => x.NewPassword)
                .NotEqual(x => x.CurrentPassword).WithMessage("New password must be different from current password");
        }

        public void ApplyCustomValidationsRules()
        {

        }

        #endregion
    }
}
