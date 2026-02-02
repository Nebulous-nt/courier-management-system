using FluentValidation;

namespace UserService.Application.Validators;
public class CreateUserValidator : AbstractValidator<CreateUserCommand>
{
    public CreateUserValidator()
    {
        RuleFor(x => x.Firstname)
            .NotEmpty().WithMessage("Firstname is required.")
            .MaximumLength(50).WithMessage("Firstname cannot exceed 50 characters.");

        RuleFor(x => x.Lastname)
            .NotEmpty().WithMessage("Lastname is required.")
            .MaximumLength(50).WithMessage("Lastname cannot exceed 50 characters.");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required.")
            .EmailAddress().WithMessage("Invalid email format.");

        RuleFor(x => x.PhoneNumber)
            .NotEmpty().WithMessage("Phone number is required.")
            .Matches(@"^\+?[1-9]\d{1,14}$").WithMessage("Invalid phone number format.");

        RuleFor(x => x.PasswordHash)
            .NotEmpty().WithMessage("Password is required.")
            .MinimumLength(6).WithMessage("Password must be at least 6 characters long.");

        When(x => x.AccountType == UserService.Domain.Entities.AccountType.Company, () =>
        {
            RuleFor(x => x.CompanyName)
                .NotEmpty().WithMessage("Company name is required for company accounts.")
                .MaximumLength(100).WithMessage("Company name cannot exceed 100 characters.");

            RuleFor(x => x.Role)
                .NotEmpty().WithMessage("Role is required for company accounts.")
                .MaximumLength(50).WithMessage("Role cannot exceed 50 characters.");
            RuleFor(x => x.CompanyAddress)
                .NotNull().WithMessage("Company address is required for company accounts.");
        });
        When(x => x.AccountType == UserService.Domain.Entities.AccountType.Personal, () =>
        {
            RuleFor(x => x.PersonalAddress)
                .NotNull().WithMessage("Personal address is required for personal accounts.");
        });
    }
}
