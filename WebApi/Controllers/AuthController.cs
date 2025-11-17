using Application.Features.Auth.GetAccessToken;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using WebApi.DTOs.Auth.GetAccessToken;

namespace WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly ISender _sender;

    public AuthController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPost]
    public async Task<IActionResult> GetTokenAsync(
        [FromBody] GetAccessTokenRequestBody data)
    {
        var query = new GetAccessTokenQuery
        {
            Email = data.Email,
            Password = data.Password
        };

        string token = await _sender.Send(query);

        return Ok(token);
    }
}
