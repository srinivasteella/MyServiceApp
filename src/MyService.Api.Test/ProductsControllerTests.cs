using FluentAssertions;
using MyService.Api.Controllers;
using MyService.Api.Models;
using MyService.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using NSubstitute;
using Xunit;

namespace MyService.Api.Test
{
    public class ProductsControllerTests
    {
        private readonly ProductsController _controller;
        private readonly IProductService _productService;
        private readonly ILogger<ProductsController> _logger;

        public ProductsControllerTests()
        {
            _productService = Substitute.For<IProductService>();
            _logger = Substitute.For<ILogger<ProductsController>>();
            _controller = new ProductsController(_productService, _logger);
        }

        [Fact]
        public async Task GetProducts_ShouldReturnOk_WithProducts()
        {
            // Arrange
            var products = new List<ProductResponse>
            {
                new() { Id = 1, Name = "Test Product 1", Price = 10.99m, Category = "Test" },
                new() { Id = 2, Name = "Test Product 2", Price = 20.99m, Category = "Test" }
            };
            _productService.GetAllProductsAsync().Returns(products);

            // Act
            var result = await _controller.GetProducts();

            // Assert
            var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
            var returnedProducts = okResult.Value.Should().BeAssignableTo<IEnumerable<ProductResponse>>().Subject;
            returnedProducts.Should().HaveCount(2);
        }

        [Fact]
        public async Task GetProduct_WithValidId_ShouldReturnOk()
        {
            // Arrange
            var productId = 1;
            var product = new ProductResponse { Id = productId, Name = "Test Product", Price = 10.99m, Category = "Test" };
            _productService.GetProductByIdAsync(productId).Returns(product);

            // Act
            var result = await _controller.GetProduct(productId);

            // Assert
            var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
            var returnedProduct = okResult.Value.Should().BeOfType<ProductResponse>().Subject;
            returnedProduct.Id.Should().Be(productId);
        }

        [Fact]
        public async Task GetProduct_WithInvalidId_ShouldReturnNotFound()
        {
            // Arrange
            var productId = 999;
            _productService.GetProductByIdAsync(productId).Returns((ProductResponse?)null);

            // Act
            var result = await _controller.GetProduct(productId);

            // Assert
            result.Result.Should().BeOfType<NotFoundObjectResult>();
        }

        [Fact]
        public async Task CreateProduct_WithValidRequest_ShouldReturnCreated()
        {
            // Arrange
            var request = new CreateProductRequest
            {
                Name = "New Product",
                Description = "Test Description",
                Price = 15.99m,
                Category = "Test"
            };
            var createdProduct = new ProductResponse
            {
                Id = 1,
                Name = request.Name,
                Description = request.Description,
                Price = request.Price,
                Category = request.Category
            };
            _productService.CreateProductAsync(request).Returns(createdProduct);

            // Act
            var result = await _controller.CreateProduct(request);

            // Assert
            var createdResult = result.Result.Should().BeOfType<CreatedAtActionResult>().Subject;
            var returnedProduct = createdResult.Value.Should().BeOfType<ProductResponse>().Subject;
            returnedProduct.Name.Should().Be(request.Name);
        }

        [Fact]
        public async Task DeleteProduct_WithValidId_ShouldReturnNoContent()
        {
            // Arrange
            var productId = 1;
            _productService.DeleteProductAsync(productId).Returns(true);

            // Act
            var result = await _controller.DeleteProduct(productId);

            // Assert
            result.Should().BeOfType<NoContentResult>();
        }

        [Fact]
        public async Task DeleteProduct_WithInvalidId_ShouldReturnNotFound()
        {
            // Arrange
            var productId = 999;
            _productService.DeleteProductAsync(productId).Returns(false);

            // Act
            var result = await _controller.DeleteProduct(productId);

            // Assert
            result.Should().BeOfType<NotFoundObjectResult>();
        }
    }
}