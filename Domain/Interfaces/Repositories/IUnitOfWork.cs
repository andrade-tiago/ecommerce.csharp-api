using Domain.Interfaces.Repositories.Repositories;

namespace Domain.Interfaces.Repositories;

public interface IUnitOfWork : IDisposable
{
    ICartItemRepository CartItems { get; }
    ICustomerRepository Customers { get; }
    IOrderItemRepository OrderItems { get; }
    IOrderRepository Orders { get; }
    IProductRepository Products { get; }

    Task<int> CommitAsync();
}
