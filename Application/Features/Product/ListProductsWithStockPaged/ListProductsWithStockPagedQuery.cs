using Application.DTOs;
using Application.Models.DTOs;
using MediatR;

namespace Application.Features.Product.ListProductsWithStockPaged;

public class ListProductsWithStockPagedQuery : IRequest<Pagination<ProductDto>>
{
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
}
