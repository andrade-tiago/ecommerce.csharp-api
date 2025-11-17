using FluentValidation;

namespace Application.Features.CustomerFeatures.CreateCustomer;

public class CreateCustomerCommandValidator : AbstractValidator<CreateCustomerCommand>
{
    private readonly int MinPasswordLength = 8;
    private readonly int MaxPasswordLength = 72;
    private readonly int LegalAge = 18;

    private static DateOnly Today => DateOnly.FromDateTime(DateTime.Today);

    public CreateCustomerCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Name is required.");

        RuleFor(x => x.Email)
            .NotEmpty()
            .WithMessage("Email is required.")

            .EmailAddress()
            .WithMessage("Email is not a valid email address.");

        RuleFor(x => x.Birth)
            .NotNull()
            .WithMessage("Birth date is required.")

            .LessThan(Today)
            .WithMessage("Birth date must be a past date.")

            .Must(BeOfLegalAge)
            .WithMessage("Customer must be of legal age.");

        RuleFor(x => x.Password)
            .Length(MinPasswordLength, MaxPasswordLength)
            .WithMessage($"Password must have between {MinPasswordLength} and {MaxPasswordLength} characters")

            .Matches(@"[A-Z]+")
            .WithMessage("Password must contain at least one uppercase letter.")

            .Matches(@"[a-z]+")
            .WithMessage("Password must contain at least one lowercase letter.")

            .Matches(@"[0-9]+")
            .WithMessage("Password must contain at least one number.")

            .Matches(@"[\!\?\*\.\@\#\$\%\&\/]+")
            .WithMessage("Password must contain at least one special character (!?*.@#$%&/).");
    }

    private bool BeOfLegalAge(DateOnly birth)
    {
        return Today.AddYears(-LegalAge) >= birth;
    }
}
