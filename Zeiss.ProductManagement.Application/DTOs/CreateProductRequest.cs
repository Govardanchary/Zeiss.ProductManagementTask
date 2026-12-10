
namespace Zeiss.ProductManagement.Application.DTOs;

public class CreateProductRequest
{
    public string ProductName { get; set; } = string.Empty;

    public string? Description { get; set; }

    public decimal Price { get; set; }

    public int StockAvailable { get; set; }
}
