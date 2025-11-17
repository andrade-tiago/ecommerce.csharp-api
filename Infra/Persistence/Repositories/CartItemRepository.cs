using Domain.Entities;
using Domain.Interfaces.Repositories.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Infra.Persistence.Repositories;

public class CartItemRepository : ICartItemRepository
{
    private readonly AppDbContext _dbContext;

    public CartItemRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task AddAsync(CartItem item)
    {
        await _dbContext.CartItems.AddAsync(item);
    }

    public Task DeleteAsync(CartItem item)
    {
        _dbContext.CartItems.Remove(item);
        return Task.CompletedTask;
    }

    public async Task<CartItem?> GetByIdAsync(Guid id)
    {
        return await _dbContext.CartItems.FirstOrDefaultAsync(i => i.Id == id);
    }

    public async Task<IEnumerable<CartItem>> ListByCustomerIdAsync(Guid customerId)
    {
        return await _dbContext.CartItems
            .Where(i => i.CustomerId == customerId)
            .ToListAsync();
    }

    public Task UpdateAsync(CartItem item)
    {
        _dbContext.CartItems.Update(item);
        return Task.CompletedTask;
    }
}
