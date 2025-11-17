using FluentValidation;

namespace Application.Features.Cart.ListCartItemsByCustomer;

public class ListCartItemsByCustomerQueryValidator
    : AbstractValidator<ListCartItemsByCustomerQuery>
{
    public ListCartItemsByCustomerQueryValidator()
    {
        RuleFor(x => x.CustomerId)
            .NotEmpty()
            .WithMessage("Customer ID is required.");
    }
}
