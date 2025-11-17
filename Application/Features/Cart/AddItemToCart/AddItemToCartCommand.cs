using MediatR;

namespace Application.Features.Cart.AddItem;

public class AddItemToCartCommand : IRequest<Guid>
{
    public Guid CustomerId { get; set; }
    public Guid ProductId { get; set; }
    public int Quantity { get; set; }
}
