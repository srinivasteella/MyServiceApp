using MyService.Api.Models;

namespace MyService.Api.Services
{
    public class ProductService : IProductService
    {
        private static readonly List<ProductResponse> _products = new()
        {
            new ProductResponse
            {
                Id = 1,
                Name = "Laptop",
                Description = "High-performance laptop for development",
                Price = 1299.99m,
                Category = "Electronics",
                IsActive = true,
                CreatedAt = DateTime.UtcNow.AddDays(-30)
            },
            new ProductResponse
            {
                Id = 2,
                Name = "Wireless Mouse",
                Description = "Ergonomic wireless mouse",
                Price = 59.99m,
                Category = "Electronics",
                IsActive = true,
                CreatedAt = DateTime.UtcNow.AddDays(-15)
            },
            new ProductResponse
            {
                Id = 3,
                Name = "Coffee Mug",
                Description = "Insulated coffee mug",
                Price = 24.99m,
                Category = "Office",
                IsActive = true,
                CreatedAt = DateTime.UtcNow.AddDays(-5)
            }
        };

        private static int _nextId = 4;
        private readonly ILogger<ProductService> _logger;

        public ProductService(ILogger<ProductService> logger)
        {
            _logger = logger;
        }

        public async Task<IEnumerable<ProductResponse>> GetAllProductsAsync()
        {
            _logger.LogInformation("Retrieving all products");
            await Task.Delay(50); // Simulate async operation
            return _products.Where(p => p.IsActive).ToList();
        }

        public async Task<ProductResponse?> GetProductByIdAsync(int id)
        {
            _logger.LogInformation("Retrieving product with ID: {ProductId}", id);
            await Task.Delay(50); // Simulate async operation
            return _products.FirstOrDefault(p => p.Id == id && p.IsActive);
        }

        public async Task<ProductResponse> CreateProductAsync(CreateProductRequest request)
        {
            _logger.LogInformation("Creating new product: {ProductName}", request.Name);
            
            var product = new ProductResponse
            {
                Id = _nextId++,
                Name = request.Name,
                Description = request.Description,
                Price = request.Price,
                Category = request.Category,
                IsActive = request.IsActive,
                CreatedAt = DateTime.UtcNow
            };

            _products.Add(product);
            await Task.Delay(50); // Simulate async operation
            
            _logger.LogInformation("Created product with ID: {ProductId}", product.Id);
            return product;
        }

        public async Task<ProductResponse?> UpdateProductAsync(int id, UpdateProductRequest request)
        {
            _logger.LogInformation("Updating product with ID: {ProductId}", id);
            
            var product = _products.FirstOrDefault(p => p.Id == id && p.IsActive);
            if (product == null)
            {
                return null;
            }

            if (!string.IsNullOrEmpty(request.Name))
                product.Name = request.Name;
            
            if (request.Description != null)
                product.Description = request.Description;
            
            if (request.Price.HasValue)
                product.Price = request.Price.Value;
            
            if (!string.IsNullOrEmpty(request.Category))
                product.Category = request.Category;
            
            if (request.IsActive.HasValue)
                product.IsActive = request.IsActive.Value;

            product.UpdatedAt = DateTime.UtcNow;

            await Task.Delay(50); // Simulate async operation
            
            _logger.LogInformation("Updated product with ID: {ProductId}", product.Id);
            return product;
        }

        public async Task<bool> DeleteProductAsync(int id)
        {
            _logger.LogInformation("Deleting product with ID: {ProductId}", id);
            
            var product = _products.FirstOrDefault(p => p.Id == id && p.IsActive);
            if (product == null)
            {
                return false;
            }

            product.IsActive = false;
            product.UpdatedAt = DateTime.UtcNow;

            await Task.Delay(50); // Simulate async operation
            
            _logger.LogInformation("Deleted product with ID: {ProductId}", product.Id);
            return true;
        }
    }
}