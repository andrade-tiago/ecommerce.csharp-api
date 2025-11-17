using Domain.Interfaces.Repositories;
using MediatR;

namespace Application.Features.Cart.RemoveItemFromCart;

public class RemoveItemFromCartHandler : IRequestHandler<RemoveItemFromCartCommand>
{
    private IUnitOfWork _unitOfWork;

    public RemoveItemFromCartHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(RemoveItemFromCartCommand request, CancellationToken cancellationToken)
    {
        var cartItem = await _unitOfWork.CartItems.GetByIdAsync(request.CartItemId)
            ?? throw new ArgumentException("Cart item does not exist.");

        await _unitOfWork.CartItems.DeleteAsync(cartItem);

        await _unitOfWork.CommitAsync();
    }
}
