using Application.DTOs;
using Application.Models.DTOs;
using AutoMapper;
using Domain.Interfaces.Repositories;
using MediatR;

namespace Application.Features.Product.ListProductsWithStockPaged;

public class ListProductsWithStockPagedHandler
    : IRequestHandler<ListProductsWithStockPagedQuery, Pagination<ProductDto>>
{
    private IUnitOfWork _unitOfWork;
    private IMapper _mapper;

    public ListProductsWithStockPagedHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Pagination<ProductDto>> Handle(
        ListProductsWithStockPagedQuery request,
        CancellationToken cancellationToken)
    {
        var response = new Pagination<ProductDto>();
        response.PageSize = request.PageSize;
        response.PageNumber = request.PageNumber;

        response.TotalItems = await _unitOfWork.Products
            .CountProductsWithStockAsync();

        if (response.TotalItems == 0)
        {
            return response;
        }
        if (request.PageNumber > response.TotalItems)
        {
            return response;
        }

        var products = await _unitOfWork.Products
            .ListProductsWithStockPagedAsync(request.PageSize, request.PageNumber);

        response.Content = _mapper.Map<List<ProductDto>>(products);

        return response;
    }
}
