using Domain.Entities;
using Domain.Interfaces.Repositories.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Infra.Persistence.Repositories;

public class CustomerRepository : ICustomerRepository
{
    private readonly AppDbContext _dbContext;

    public CustomerRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task AddAsync(Customer customer)
    {
        await _dbContext.Customers.AddAsync(customer);
    }

    public Task DeleteAsync(Customer customer)
    {
        throw new NotImplementedException();
    }

    public async Task<bool> ExistsByEmailAsync(string email)
    {
        return await _dbContext.Customers.AnyAsync(c =>  c.Email == email);
    }

    public async Task<bool> ExistsByIdAsync(Guid id)
    {
        return await _dbContext.Customers.AllAsync(c => c.Id == id);
    }

    public async Task<Customer?> GetByEmailAsync(string email)
    {
        return await _dbContext.Customers.FirstOrDefaultAsync(c => c.Email == email);
    }

    public async Task<Customer?> GetByIdAsync(Guid id)
    {
        return await _dbContext.Customers.FirstOrDefaultAsync(c => c.Id == id);
    }

    public Task UpdateAsync(Customer customer)
    {
        _dbContext.Customers.Update(customer);
        return Task.CompletedTask;
    }
}
