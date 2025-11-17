using Application.Models;
using Domain.Entities;

namespace Application.Interfaces;

public interface ITokenProvider
{
    string GenerateToken(TokenPayload payload);
}
