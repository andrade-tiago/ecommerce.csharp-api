using Domain.Entities;
using Domain.Interfaces.Repositories.Generics;

namespace Domain.Interfaces.Repositories.Repositories;

public interface ICustomerRepository : IRepositoryBasics<Customer>
{
    Task<bool> ExistsByEmailAsync(string email);
    Task<bool> ExistsByIdAsync(Guid id);
    Task<Customer?> GetByEmailAsync(string email);
}
