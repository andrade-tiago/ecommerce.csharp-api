using Domain.Interfaces.Repositories;
using Domain.Interfaces.Repositories.Repositories;
using Infra.Persistence.Repositories;

namespace Infra.Persistence;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _dbContext;
    private ICartItemRepository? _cartItemRepository;
    private ICustomerRepository? _customerRepository;
    private IOrderItemRepository? _orderItemRepository;
    private IOrderRepository? _orderRepository;
    private IProductRepository? _productRepository;

    public UnitOfWork(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public ICartItemRepository CartItems
        => _cartItemRepository ??= new CartItemRepository(_dbContext);

    public ICustomerRepository Customers
        => _customerRepository ??= new CustomerRepository(_dbContext);

    public IOrderItemRepository OrderItems
        => _orderItemRepository ??= new OrderItemRepository(_dbContext);

    public IOrderRepository Orders
        => _orderRepository ??= new OrderRepository(_dbContext);

    public IProductRepository Products
        => _productRepository ??= new ProductRepository(_dbContext);

    public async Task<int> CommitAsync()
    {
        return await _dbContext.SaveChangesAsync();
    }

    public void Dispose()
    {
        _dbContext.Dispose();
        GC.SuppressFinalize(this);
    }
}
