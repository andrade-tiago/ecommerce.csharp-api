using Domain.Entities;
using Domain.Interfaces.Repositories.Generics;

namespace Domain.Interfaces.Repositories.Repositories;

public interface IProductRepository : IRepositoryBasics<Product>
{
    Task<int> CountProductsWithStockAsync();
    Task<IEnumerable<Product>> ListProductsWithStockPagedAsync(int pageSize, int pageNumber);
}
