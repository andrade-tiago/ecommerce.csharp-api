using FluentValidation;

namespace Application.Features.Auth.GetAccessToken;

public class GetAccessTokenValidator : AbstractValidator<GetAccessTokenQuery>
{
    public GetAccessTokenValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty()
            .WithMessage("Email is required.")

            .EmailAddress()
            .WithMessage("Email must be a valid email address.");

        RuleFor(x => x.Password)
            .NotEmpty()
            .WithMessage("Password is required.");
    }
}
