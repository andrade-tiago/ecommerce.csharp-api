using Application.Models.DTOs;
using MediatR;

namespace Application.Features.Cart.ListCartItemsByCustomer;

public class ListCartItemsByCustomerQuery : IRequest<IEnumerable<CartItemDto>>
{
    public Guid CustomerId { get; set; }
}
