using Application.Interfaces;
using Application.Models;
using Domain.Interfaces.Repositories;
using MediatR;

namespace Application.Features.Auth.GetAccessToken;

public class GetAccessTokenHandler : IRequestHandler<GetAccessTokenQuery, string>
{
    private IUnitOfWork _unitOfWork;
    private IPasswordHasher _passwordHasher;
    private ITokenProvider _tokenProvider;

    public GetAccessTokenHandler(
        IUnitOfWork unitOfWork,
        IPasswordHasher passwordHasher,
        ITokenProvider tokenProvider)
    {
        _unitOfWork = unitOfWork;
        _passwordHasher = passwordHasher;
        _tokenProvider = tokenProvider;
    }

    public async Task<string> Handle(GetAccessTokenQuery request, CancellationToken cancellationToken)
    {
        var customer = await _unitOfWork.Customers.GetByEmailAsync(request.Email)
            ?? throw new ArgumentException("Incorrect email or password");

        bool isMatch = _passwordHasher.VerifyPassword(request.Password, customer.Pass);

        if (!isMatch)
        {
            throw new ArgumentException("Incorrect email or password");
        }

        var tokenPayload = new TokenPayload
        {
            CustomerId = customer.Id,
            CustomerEmail = customer.Email,
        };

        string token = _tokenProvider.GenerateToken(tokenPayload);
        return token;
    }
}
