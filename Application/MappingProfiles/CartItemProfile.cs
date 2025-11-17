using Application.Models.DTOs;
using AutoMapper;
using Domain.Entities;

namespace Application.MappingProfiles;

class CartItemProfile : Profile
{
    public CartItemProfile()
    {
        CreateMap<CartItem, CartItemDto>();
    }
}
