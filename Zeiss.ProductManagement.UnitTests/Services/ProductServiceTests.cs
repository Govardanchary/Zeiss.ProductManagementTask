
using Moq;
using Xunit;
using Zeiss.ProductManagement.Application.Interfaces;
using Zeiss.ProductManagement.Application.Services;
using Zeiss.ProductManagement.Domain.Entities;

namespace Zeiss.ProductManagement.UnitTests.Services;

public class ProductServiceTests
{
    private readonly Mock<IProductRepository> _repositoryMock;
    private readonly ProductService _productService;

    public ProductServiceTests()
    {
        _repositoryMock = new Mock<IProductRepository>();
        _productService = new ProductService(_repositoryMock.Object);
    }

    [Fact]
    public async Task CreateAsync_ValidProduct_ReturnsCreatedProduct()
    {
        // Arrange
        var product = new Product
        {
            ProductName = "Laptop",
            Description = "Dell Laptop",
            Price = 55000,
            StockAvailable = 10
        };

        _repositoryMock
            .Setup(r => r.CreateAsync(It.IsAny<Product>()))
            .ReturnsAsync(product);

        // Act
        var result = await _productService.CreateAsync(product);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Laptop", result.ProductName);

        _repositoryMock.Verify(
            r => r.CreateAsync(It.IsAny<Product>()),
            Times.Once);
    }

    [Fact]
    public async Task CreateAsync_EmptyProductName_ThrowsException()
    {
        // Arrange
        var product = new Product
        {
            ProductName = "",
            Price = 1000,
            StockAvailable = 5
        };

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(
            () => _productService.CreateAsync(product));

        _repositoryMock.Verify(
            r => r.CreateAsync(It.IsAny<Product>()),
            Times.Never);
    }

    [Fact]
    public async Task CreateAsync_NegativePrice_ThrowsException()
    {
        // Arrange
        var product = new Product
        {
            ProductName = "Laptop",
            Price = -100,
            StockAvailable = 5
        };

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(
            () => _productService.CreateAsync(product));
    }

    [Fact]
    public async Task CreateAsync_NegativeStock_ThrowsException()
    {
        // Arrange
        var product = new Product
        {
            ProductName = "Laptop",
            Price = 1000,
            StockAvailable = -5
        };

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(
            () => _productService.CreateAsync(product));
    }

    [Fact]
    public async Task DecrementStockAsync_ValidRequest_CallsRepository()
    {
        // Arrange
        _repositoryMock
            .Setup(r => r.UpdateStockAsync(100000, 5, false))
            .ReturnsAsync(true);

        // Act
        var result = await _productService.DecrementStockAsync(100000, 5);

        // Assert
        Assert.True(result);

        _repositoryMock.Verify(
            r => r.UpdateStockAsync(100000, 5, false),
            Times.Once);
    }

    [Fact]
    public async Task AddStockAsync_ValidRequest_CallsRepository()
    {
        // Arrange
        _repositoryMock
            .Setup(r => r.UpdateStockAsync(100000, 20, true))
            .ReturnsAsync(true);

        // Act
        var result = await _productService.AddStockAsync(100000, 20);

        // Assert
        Assert.True(result);

        _repositoryMock.Verify(
            r => r.UpdateStockAsync(100000, 20, true),
            Times.Once);
    }

    [Fact]
    public async Task DecrementStockAsync_ZeroQuantity_ThrowsException()
    {
        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(
            () => _productService.DecrementStockAsync(100000, 0));

        _repositoryMock.Verify(
            r => r.UpdateStockAsync(
                It.IsAny<int>(), It.IsAny<int>(), It.IsAny<bool>()),
            Times.Never);
    }

    [Fact]
    public async Task CreateAsync_ProductNameExceeds150Characters_ThrowsException()
    {
        var product = new Product
        {
            ProductName = new string('A', 151),
            Price = 1000,
            StockAvailable = 5
        };

        await Assert.ThrowsAsync<ArgumentException>(
            () => _productService.CreateAsync(product));
    }

    [Fact]
    public async Task CreateAsync_DescriptionExceeds500Characters_ThrowsException()
    {
        var product = new Product
        {
            ProductName = "Laptop",
            Description = new string('A', 501),
            Price = 1000,
            StockAvailable = 5
        };

        await Assert.ThrowsAsync<ArgumentException>(
            () => _productService.CreateAsync(product));
    }

    [Fact]
    public async Task AddStockAsync_NegativeQuantity_ThrowsException()
    {
        await Assert.ThrowsAsync<ArgumentException>(
            () => _productService.AddStockAsync(100000, -5));

        _repositoryMock.Verify(
            r => r.UpdateStockAsync(
                It.IsAny<int>(), It.IsAny<int>(), It.IsAny<bool>()),
            Times.Never);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsAllProducts()
    {
        var products = new List<Product>
        {
            new Product
            {
                ProductId = 100000,
                ProductName = "Laptop",
                Price = 55000,
                StockAvailable = 10
            },
            new Product
            {
                ProductId = 100001,
                ProductName = "Mouse",
                Price = 1200,
                StockAvailable = 25
            }
        };

        _repositoryMock
            .Setup(r => r.GetAllAsync())
            .ReturnsAsync(products);

        var result = await _productService.GetAllAsync();

        Assert.Equal(2, result.Count);
    }

    [Fact]
    public async Task GetByIdAsync_ValidId_ReturnsProduct()
    {
        var product = new Product
        {
            ProductId = 100000,
            ProductName = "Laptop"
        };

        _repositoryMock
            .Setup(r => r.GetByIdAsync(100000))
            .ReturnsAsync(product);

        var result = await _productService.GetByIdAsync(100000);

        Assert.NotNull(result);
        Assert.Equal(100000, result.ProductId);
    }

    [Fact]
    public async Task GetByIdAsync_InvalidId_ReturnsNull()
    {
        var result = await _productService.GetByIdAsync(0);

        Assert.Null(result);

        _repositoryMock.Verify(
            r => r.GetByIdAsync(It.IsAny<int>()),
            Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_ValidProduct_ReturnsTrue()
    {
        var product = new Product
        {
            ProductId = 100000,
            ProductName = "Updated Laptop",
            Price = 58000,
            StockAvailable = 15
        };

        _repositoryMock
            .Setup(r => r.UpdateAsync(product))
            .ReturnsAsync(true);

        var result = await _productService.UpdateAsync(product);

        Assert.True(result);

        _repositoryMock.Verify(
            r => r.UpdateAsync(product),
            Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_ValidId_ReturnsTrue()
    {
        _repositoryMock
            .Setup(r => r.DeleteAsync(100000))
            .ReturnsAsync(true);

        var result = await _productService.DeleteAsync(100000);

        Assert.True(result);

        _repositoryMock.Verify(
            r => r.DeleteAsync(100000),
            Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_InvalidId_ThrowsException()
    {
        await Assert.ThrowsAsync<ArgumentException>(
            () => _productService.DeleteAsync(0));

        _repositoryMock.Verify(
            r => r.DeleteAsync(It.IsAny<int>()),
            Times.Never);
    }

}
