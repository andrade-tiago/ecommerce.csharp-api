using Application.Models.DTOs;
using AutoMapper;
using Domain.Interfaces.Repositories;
using MediatR;

namespace Application.Features.Cart.ListCartItemsByCustomer;

public class ListCartItemsByCustomerHandler
    : IRequestHandler<ListCartItemsByCustomerQuery, IEnumerable<CartItemDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public ListCartItemsByCustomerHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<IEnumerable<CartItemDto>> Handle(
        ListCartItemsByCustomerQuery request,
        CancellationToken cancellationToken)
    {
        bool customerExists = await _unitOfWork.Customers
            .ExistsByIdAsync(request.CustomerId);

        if (!customerExists)
        {
            throw new ArgumentException("Customer does not exist.");
        }

        var cartItems = await _unitOfWork.CartItems
            .ListByCustomerIdAsync(request.CustomerId);

        return _mapper.Map<List<CartItemDto>>(cartItems);
    }
}
