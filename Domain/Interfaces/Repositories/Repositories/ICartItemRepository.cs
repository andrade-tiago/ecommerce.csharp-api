using Domain.Entities;
using Domain.Interfaces.Repositories.Generics;

namespace Domain.Interfaces.Repositories.Repositories;

public interface ICartItemRepository : IRepositoryBasics<CartItem>
{
    Task<IEnumerable<CartItem>> ListByCustomerIdAsync(Guid customerId);
}
