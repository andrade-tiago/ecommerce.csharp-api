using Application.Models.DTOs;
using MediatR;

namespace Application.Features.Customer.GetCustomerById;

public class GetCustomerByIdQuery : IRequest<CustomerDto?>
{
    public Guid Id { get; set; }
}
