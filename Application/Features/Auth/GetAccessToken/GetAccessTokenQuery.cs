using MediatR;

namespace Application.Features.Auth.GetAccessToken;

public class GetAccessTokenQuery : IRequest<string>
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
