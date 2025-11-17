using Domain.Entities;
using Domain.Interfaces.Repositories.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Infra.Persistence.Repositories;

public class OrderRepository : IOrderRepository
{
    private readonly AppDbContext _dbContext;

    public OrderRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task AddAsync(Order order)
    {
        await _dbContext.Orders.AddAsync(order);
    }

    public Task DeleteAsync(Order order)
    {
        throw new NotImplementedException();
    }

    public async Task<Order?> GetByIdAsync(Guid id)
    {
        return await _dbContext.Orders.FirstOrDefaultAsync(o => o.Id == id);
    }

    public Task UpdateAsync(Order order)
    {
        _dbContext.Orders.Update(order);
        return Task.CompletedTask;
    }
}
