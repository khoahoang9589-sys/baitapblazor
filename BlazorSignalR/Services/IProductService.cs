using ProductSignalRDemo.Models;

namespace ProductSignalRDemo.Services;

public interface IProductService
{
    IEnumerable<Product> GetAll();
    Task AddAsync(Product product);
    Task UpdateAsync(Product product);
    Task DeleteAsync(int id);
}
