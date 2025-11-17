using Domain.Interfaces.Repositories;
using MediatR;

namespace Application.Features.Product.CreateProduct;

public class CreateProductHandler : IRequestHandler<CreateProductCommand, Guid>
{
    private readonly IUnitOfWork _unitOfWork;

    public CreateProductHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;

        var newProduct = new Domain.Entities.Product
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            UnitPrice = request.UnitPrice,
            Stock = request.Stock,
            CreatedAt = now,
            UpdatedAt = now,
        };

        await _unitOfWork.Products.AddAsync(newProduct);

        await _unitOfWork.CommitAsync();
        return newProduct.Id;
    }
}
