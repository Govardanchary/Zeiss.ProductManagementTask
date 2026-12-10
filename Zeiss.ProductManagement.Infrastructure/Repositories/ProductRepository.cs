
using Microsoft.EntityFrameworkCore;
using Zeiss.ProductManagement.Application.Interfaces;
using Zeiss.ProductManagement.Domain.Entities;
using Zeiss.ProductManagement.Infrastructure.Persistence;

namespace Zeiss.ProductManagement.Infrastructure.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly AppDbContext _context;

    public ProductRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Product> CreateAsync(Product product)
    {
        product.CreatedDate = DateTime.UtcNow;

        await _context.Products.AddAsync(product);
        await _context.SaveChangesAsync();

        return product;
    }

    public async Task<List<Product>> GetAllAsync()
    {
        return await _context.Products
            .AsNoTracking()
            .OrderBy(p => p.ProductId)
            .ToListAsync();
    }

    public async Task<Product?> GetByIdAsync(int id)
    {
        return await _context.Products
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.ProductId == id);
    }

    public async Task<bool> UpdateAsync(Product product)
    {
        var existingProduct = await _context.Products
            .FirstOrDefaultAsync(p => p.ProductId == product.ProductId);

        if (existingProduct == null)
            return false;

        existingProduct.ProductName = product.ProductName;
        existingProduct.Description = product.Description;
        existingProduct.Price = product.Price;
        existingProduct.StockAvailable = product.StockAvailable;
        existingProduct.ModifiedDate = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var product = await _context.Products
            .FirstOrDefaultAsync(p => p.ProductId == id);

        if (product == null)
            return false;

        _context.Products.Remove(product);
        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> UpdateStockAsync(
        int id, int quantity, bool isAddition)
    {
        if (quantity <= 0)
            return false;

        var query = _context.Products
            .Where(p => p.ProductId == id);

        var affectedRows = isAddition
            ? await query
                .Where(p => p.StockAvailable <= int.MaxValue - quantity)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(
                        p => p.StockAvailable,
                        p => p.StockAvailable + quantity))
            : await query
                .Where(p => p.StockAvailable >= quantity)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(
                        p => p.StockAvailable,
                        p => p.StockAvailable - quantity));

        return affectedRows > 0;
    }
}
