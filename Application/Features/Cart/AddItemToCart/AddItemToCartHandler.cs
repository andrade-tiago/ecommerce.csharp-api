using Domain.Entities;
using Domain.Interfaces.Repositories;
using MediatR;

namespace Application.Features.Cart.AddItem;

public class AddItemToCartHandler : IRequestHandler<AddItemToCartCommand, Guid>
{
    private readonly IUnitOfWork _unitOfWork;

    public AddItemToCartHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(AddItemToCartCommand request, CancellationToken cancellationToken)
    {
        var customerExists = await _unitOfWork.Customers.ExistsByIdAsync(request.CustomerId);
        if (!customerExists)
        {
            throw new ArgumentException("Customer with Id does not exist.");
        }

        var product = await _unitOfWork.Products.GetByIdAsync(request.ProductId)
            ?? throw new ArgumentException("Product with Id does not exist.");

        if (product.Stock < request.Quantity)
        {
            throw new ArgumentException("Request quantity is greater than quantity in stock.");
        }

        var newCartItem = new CartItem
        {
            Id = Guid.NewGuid(),
            CustomerId = request.CustomerId,
            ProductId = request.ProductId,
            Quantity = request.Quantity,
            AddedAt = DateTime.UtcNow,
        };

        await _unitOfWork.CartItems.AddAsync(newCartItem);

        await _unitOfWork.CommitAsync();
        return newCartItem.Id;
    }
}
