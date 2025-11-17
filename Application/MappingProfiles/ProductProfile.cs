using Application.Models.DTOs;
using AutoMapper;
using Domain.Entities;

namespace Application.MappingProfiles;

public class ProductProfile : Profile
{
    public ProductProfile()
    {
        CreateMap<Product, ProductDto>();
    }
}
