using System.Security.Claims;
using Application.Features.Cart.AddItem;
using Application.Features.Cart.ListCartItemsByCustomer;
using Application.Features.Cart.RemoveItemFromCart;
using Application.Features.Cart.UpdateItemFromCart;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApi.DTOs.Cart.AddItemToCart;
using WebApi.DTOs.Cart.UpdateItemFromCart;

namespace WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class CartController : ControllerBase
{
    private readonly ISender _sender;

    public CartController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPost]
    public async Task<IActionResult> AddItemAsync(
        [FromBody] AddItemToCartRequestBody data)
    {
        var customerId = Guid.Parse(
            User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)!.Value);

        var command = new AddItemToCartCommand
        {
            CustomerId = customerId,
            ProductId = data.ProductId,
            Quantity = data.Quantity,
        };

        var newCartItemId = await _sender.Send(command);

        return Created();
    }

    [HttpGet]
    public async Task<IActionResult> ListByCustomerAsync()
    {
        var customerId = Guid.Parse(
            User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)!.Value);

        var query = new ListCartItemsByCustomerQuery
        {
            CustomerId = customerId,
        };

        var result = await _sender.Send(query);

        return Ok(result);
    }

    [HttpDelete("{cartItemId}")]
    public async Task<IActionResult> RemoveItemFromCartAsync(
        [FromRoute] Guid cartItemId)
    {
        var command = new RemoveItemFromCartCommand
        {
            CartItemId = cartItemId,
        };

        await _sender.Send(command);

        return Ok();
    }

    [HttpPatch("{cartItemId}")]
    public async Task<IActionResult> UpdateItemFromCartAsync(
        [FromRoute] Guid cartItemId,
        [FromBody] UpdateItemFromCartRequestBody data)
    {
        var command = new UpdateItemFromCartCommand
        {
            CartItemId = cartItemId,
            Quantity = data.Quantity,
        };

        await _sender.Send(command);

        return Ok();
    }
}
