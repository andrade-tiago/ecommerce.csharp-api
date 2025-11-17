using FluentValidation;

namespace Application.Features.Cart.UpdateItemFromCart;

public class UpdateItemFromCartCommandValidator : AbstractValidator<UpdateItemFromCartCommand>
{
    public UpdateItemFromCartCommandValidator()
    {
        RuleFor(x => x.CartItemId)
            .NotEmpty()
            .WithMessage("Cart item ID is required");

        RuleFor(x => x.Quantity)
            .GreaterThanOrEqualTo(1)
            .WithMessage("Item quantity must be greater than 1.");
    }
}
