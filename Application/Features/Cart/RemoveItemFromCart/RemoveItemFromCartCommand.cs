using MediatR;

namespace Application.Features.Cart.RemoveItemFromCart;

public class RemoveItemFromCartCommand : IRequest
{
    public Guid CartItemId { get; set; }
}
