using Domain.Interfaces.Repositories;
using MediatR;

namespace Application.Features.Cart.UpdateItemFromCart;

public class UpdateItemFromCartHandler : IRequestHandler<UpdateItemFromCartCommand>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateItemFromCartHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(UpdateItemFromCartCommand request, CancellationToken cancellationToken)
    {
        var cartItem = await _unitOfWork.CartItems.GetByIdAsync(request.CartItemId)
            ?? throw new ArgumentException("Cart item does not exist.");

        var cartItemProduct = await _unitOfWork.Products.GetByIdAsync(cartItem.ProductId);
        if (cartItemProduct is null)
        {
            await _unitOfWork.CartItems.DeleteAsync(cartItem);
            await _unitOfWork.CommitAsync();

            throw new Exception("Product not found. It's possible it has been deleted.");
        }
        if (request.Quantity > cartItemProduct.Stock)
        {
            throw new ArgumentException(
                $"Request quantity is greater than product quantity in stock ({cartItemProduct.Stock})");
        }

        cartItem.Quantity = request.Quantity;
        await _unitOfWork.CartItems.UpdateAsync(cartItem);
        await _unitOfWork.CommitAsync();
    }
}
