using FluentValidation;

namespace SmartHealthcare.Application.Features.Auth.Commands.RegisterUser;

public class RegisterUserCommandValidator : AbstractValidator<RegisterUserCommand>
{
    public RegisterUserCommandValidator()
    {
        RuleFor(x => x.FirstName)
            .NotEmpty().WithMessage("First name is required.")
            .MaximumLength(50).WithMessage("First name cannot exceed 50 characters.");

        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("Last name is required.")
            .MaximumLength(50).WithMessage("Last name cannot exceed 50 characters.");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email address is required.")
            .EmailAddress().WithMessage("A valid email address is required.")
            .MaximumLength(100).WithMessage("Email cannot exceed 100 characters.");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Password is required.")
            .MinimumLength(8).WithMessage("Password must be at least 8 characters long.");

        RuleFor(x => x.Role)
            .IsInEnum().WithMessage("A valid user role must be selected.")
            .NotEqual(Domain.Enums.UserRole.SuperAdmin).WithMessage("Cannot create a SuperAdmin account through registration.");

        When(x => x.Role == Domain.Enums.UserRole.Patient, () =>
        {
            RuleFor(x => x.PhoneNumber)
                .NotEmpty().WithMessage("Phone number is required.")
                .MaximumLength(20).WithMessage("Phone number cannot exceed 20 characters.");

            RuleFor(x => x.NationalCode)
                .NotEmpty().WithMessage("National code is required.")
                .Length(10).WithMessage("National code must be exactly 10 digits.");

            RuleFor(x => x.DateOfBirth)
                .NotNull().WithMessage("Date of birth is required.")
                .LessThanOrEqualTo(_ => DateTime.UtcNow).WithMessage("Date of birth cannot be in the future.");

            RuleFor(x => x.Gender)
                .NotNull().WithMessage("Gender is required.")
                .IsInEnum().WithMessage("A valid gender must be selected.");
        });
    }
}
