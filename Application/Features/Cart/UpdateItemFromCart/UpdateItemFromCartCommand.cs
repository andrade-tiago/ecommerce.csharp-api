using MediatR;

namespace Application.Features.Cart.UpdateItemFromCart;

public class UpdateItemFromCartCommand : IRequest
{
    public Guid CartItemId { get; set; }
    public int Quantity { get; set; }
}
