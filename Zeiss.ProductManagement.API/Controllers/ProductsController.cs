
using Microsoft.AspNetCore.Mvc;
using Zeiss.ProductManagement.Application.DTOs;
using Zeiss.ProductManagement.Application.Interfaces;
using Zeiss.ProductManagement.Domain.Entities;

namespace Zeiss.ProductManagement.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ProductsController : ControllerBase
{
    private readonly IProductService _productService;

    public ProductsController(IProductService productService)
    {
        _productService = productService;
    }

    // 1. Create Product
    [HttpPost]
    public async Task<IActionResult> CreateProduct(
        [FromBody] CreateProductRequest request)
    {
        try
        {
            var product = new Product
            {
                ProductName = request.ProductName,
                Description = request.Description,
                Price = request.Price,
                StockAvailable = request.StockAvailable
            };

            var created = await _productService.CreateAsync(product);

            return CreatedAtAction(
                nameof(GetProductById),
                new { id = created.ProductId },
                MapResponse(created));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // 2. Get All Products
    [HttpGet]
    public async Task<IActionResult> GetAllProducts()
    {
        var products = await _productService.GetAllAsync();

        return Ok(products.Select(MapResponse));
    }

    // 3. Get Product By ID
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetProductById(int id)
    {
        var product = await _productService.GetByIdAsync(id);

        if (product == null)
            return NotFound(new { message = "Product not found." });

        return Ok(MapResponse(product));
    }

    // 4. Delete Product
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteProduct(int id)
    {
        try
        {
            var deleted = await _productService.DeleteAsync(id);

            if (!deleted)
                return NotFound(new { message = "Product not found." });

            return Ok(new { message = "Product deleted successfully." });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // 5. Update Product
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateProduct(
        int id, [FromBody] UpdateProductRequest request)
    {
        try
        {
            var product = new Product
            {
                ProductId = id,
                ProductName = request.ProductName,
                Description = request.Description,
                Price = request.Price,
                StockAvailable = request.StockAvailable
            };

            var updated = await _productService.UpdateAsync(product);

            if (!updated)
                return NotFound(new { message = "Product not found." });

            return Ok(new { message = "Product updated successfully." });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // 6. Decrement Stock
    [HttpPut("decrement-stock/{id:int}/{quantity:int}")]
    public async Task<IActionResult> DecrementStock(int id, int quantity)
    {
        try
        {
            var updated = await _productService.DecrementStockAsync(
                id, quantity);

            if (!updated)
                return Conflict(new
                {
                    message = "Product not found or insufficient stock."
                });

            return Ok(new { message = "Stock decremented successfully." });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // 7. Add Stock
    [HttpPut("add-to-stock/{id:int}/{quantity:int}")]
    public async Task<IActionResult> AddStock(int id, int quantity)
    {
        try
        {
            var updated = await _productService.AddStockAsync(id, quantity);

            if (!updated)
                return Conflict(new
                {
                    message = "Product not found or stock limit exceeded."
                });

            return Ok(new { message = "Stock added successfully." });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    private static ProductResponse MapResponse(Product product)
    {
        return new ProductResponse
        {
            ProductId = product.ProductId,
            ProductName = product.ProductName,
            Description = product.Description,
            Price = product.Price,
            StockAvailable = product.StockAvailable,
            CreatedDate = product.CreatedDate,
            ModifiedDate = product.ModifiedDate
        };
    }
}
