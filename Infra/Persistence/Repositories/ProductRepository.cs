using Domain.Entities;
using Domain.Interfaces.Repositories.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Infra.Persistence.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly AppDbContext _dbContext;

    public ProductRepository(AppDbContext dbContext)
    {
        this._dbContext = dbContext;
    }

    public async Task AddAsync(Product product)
    {
        await _dbContext.Products.AddAsync(product);
    }

    public Task<int> CountProductsWithStockAsync()
    {
        return _dbContext.Products.CountAsync(p => p.Stock != 0);
    }

    public Task DeleteAsync(Product product)
    {
        throw new NotImplementedException();
    }

    public async Task<Product?> GetByIdAsync(Guid id)
    {
        return await _dbContext.Products.FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<IEnumerable<Product>> ListProductsWithStockPagedAsync(int pageSize, int pageNumber)
    {
        var skip = (pageNumber - 1) * pageSize;

        return await _dbContext.Products
            .Where(p => p.Stock != 0)
            .OrderByDescending(p => p.CreatedAt)
            .Skip(skip)
            .Take(pageSize)
            .ToListAsync();
    }

    public Task UpdateAsync(Product product)
    {
        _dbContext.Products.Update(product);
        return Task.CompletedTask;
    }
}
