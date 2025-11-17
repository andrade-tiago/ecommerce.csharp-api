using Application.Models.DTOs;
using MediatR;

namespace Application.Features.Product.GetProductById;

public class GetProductByIdQuery : IRequest<ProductDto?>
{
    public Guid Id { get; set; }
}
