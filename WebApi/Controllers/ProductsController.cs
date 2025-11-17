using Application.Features.Product.CreateProduct;
using Application.Features.Product.GetProductById;
using Application.Features.Product.ListProductsWithStockPaged;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using WebApi.DTOs.Products.CreateProduct;
using WebApi.DTOs.Products.ListProductsWithStockPaged;

namespace WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ProductsController : ControllerBase
{
    private readonly ISender _sender;

    public ProductsController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPost]
    public async Task<IActionResult> CreateAsync(
        [FromBody] CreateProductRequestBody data)
    {
        var command = new CreateProductCommand
        {
            Name = data.Name,
            UnitPrice = data.UnitPrice,
            Stock = data.Stock,
        };

        var productId = await _sender.Send(command);

        return CreatedAtRoute("GetProductById", new { id = productId }, productId);
    }

    [HttpGet("{id}", Name = "GetProductById")]
    public async Task<IActionResult> GetByIdAsync(
        [FromRoute] Guid id)
    {
        var query = new GetProductByIdQuery { Id = id };

        var product = await _sender.Send(query);

        if (product is null)
        {
            return NotFound();
        }
        return Ok(product);
    }

    [HttpGet]
    public async Task<IActionResult> ListProductsWithStockPaged(
        [FromQuery] ListProductsWithStockPagedRequestParameters parameters)
    {
        var query = new ListProductsWithStockPagedQuery
        {
            PageSize = parameters.PageSize,
            PageNumber = parameters.PageNumber,
        };

        var result = await _sender.Send(query);

        return Ok(result);
    }
}
