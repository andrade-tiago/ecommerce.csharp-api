using Domain.Entities;
using Domain.Interfaces.Repositories.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Infra.Persistence.Repositories;

public class OrderItemRepository : IOrderItemRepository
{
    private readonly AppDbContext _dbContext;

    public OrderItemRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task AddAsync(OrderItem item)
    {
        await _dbContext.OrderItems.AddAsync(item);
    }

    public Task DeleteAsync(OrderItem item)
    {
        throw new NotImplementedException();
    }

    public async Task<OrderItem?> GetByIdAsync(Guid id)
    {
        return await _dbContext.OrderItems.FirstOrDefaultAsync(i => i.Id == id);
    }

    public Task UpdateAsync(OrderItem item)
    {
        _dbContext.OrderItems.Update(item);
        return Task.CompletedTask;
    }
}
