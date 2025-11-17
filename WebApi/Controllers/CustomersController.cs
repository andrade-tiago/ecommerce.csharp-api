using Application.Features.Customer.GetCustomerById;
using Application.Features.CustomerFeatures.CreateCustomer;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using WebApi.DTOs.Customers.CreateCustomer;

namespace WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CustomersController : ControllerBase
{
    private readonly ISender _sender;

    public CustomersController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPost]
    public async Task<IActionResult> CreateAsync(
        [FromBody] CreateCustomerRequestBody data)
    {
        var command = new CreateCustomerCommand
        {
            Name = data.Name,
            Email = data.Email,
            Password = data.Password,
            Birth = data.Birth,
        };

        var customerId = await _sender.Send(command);

        return CreatedAtRoute("GetCustomerById", new { id = customerId }, customerId);
    }

    [HttpGet("{id}", Name = "GetCustomerById")]
    public async Task<IActionResult> GetByIdAsync(
        [FromRoute] Guid id)
    {
        var query = new GetCustomerByIdQuery { Id = id };

        var customer = await _sender.Send(query);

        if (customer is null)
        {
            return NotFound();
        }
        return Ok(customer);
    }
}
