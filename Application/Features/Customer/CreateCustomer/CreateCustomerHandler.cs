using Application.Interfaces;
using Domain.Interfaces.Repositories;
using MediatR;

namespace Application.Features.CustomerFeatures.CreateCustomer;

public class CreateCustomerHandler : IRequestHandler<CreateCustomerCommand, Guid>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPasswordHasher _passwordHasher;

    public CreateCustomerHandler(IUnitOfWork unitOfWork, IPasswordHasher passwordHasher)
    {
        _unitOfWork = unitOfWork;
        _passwordHasher = passwordHasher;
    }

    public async Task<Guid> Handle(CreateCustomerCommand request, CancellationToken cancellationToken)
    {
        bool customerWithEmailAlreadyExists = await _unitOfWork.Customers.ExistsByEmailAsync(request.Email);
        if (customerWithEmailAlreadyExists) throw new ArgumentException("Customer with Email already exists");

        string hashedPassword = _passwordHasher.HashPassword(request.Password);

        var now = DateTime.UtcNow;

        Domain.Entities.Customer newCustomer = new()
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Email = request.Email,
            Pass = hashedPassword,
            Birth = request.Birth,
            CreatedAt = now,
            UpdatedAt = now,
        };

        await _unitOfWork.Customers.AddAsync(newCustomer);

        await _unitOfWork.CommitAsync();
        return newCustomer.Id;
    }
}
