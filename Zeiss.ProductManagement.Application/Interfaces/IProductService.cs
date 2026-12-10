
using Zeiss.ProductManagement.Domain.Entities;

namespace Zeiss.ProductManagement.Application.Interfaces;

public interface IProductService
{
    Task<Product> CreateAsync(Product product);

    Task<List<Product>> GetAllAsync();

    Task<Product?> GetByIdAsync(int id);

    Task<bool> UpdateAsync(Product product);

    Task<bool> DeleteAsync(int id);

    Task<bool> DecrementStockAsync(int id, int quantity);

    Task<bool> AddStockAsync(int id, int quantity);
}
