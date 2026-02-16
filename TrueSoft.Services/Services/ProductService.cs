using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TrueSoft.Models;

namespace TrueSoft.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;

        public ProductService(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<IEnumerable<Product>> GetAllProductsAsync()
        {
            return await _productRepository.GetAllAsync();
        }

        public async Task<Product> GetProductByIdAsync(int id)
        {
            return await _productRepository.GetByIdAsync(id);
        }

        public async Task<int> CreateProductAsync(Product product)
        {
            product.CreatedAt = DateTime.Now;
            return await _productRepository.AddAsync(product);
        }

        public async Task<bool> UpdateProductAsync(Product product)
        {
            return await _productRepository.UpdateAsync(product);
        }

        public async Task<bool> DeleteProductAsync(int id)
        {
            return await _productRepository.DeleteAsync(id);
        }

        public async Task<IEnumerable<Product>> SearchProductsAsync(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return await GetAllProductsAsync();

            return await _productRepository.SearchAsync(searchTerm);
        }

        public Task<bool> ValidateProductAsync(Product product, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(product.Name))
            {
                errorMessage = "Product name is required.";
                return Task.FromResult(false);
            }

            if (product.Price < 0)
            {
                errorMessage = "Price cannot be negative.";
                return Task.FromResult(false);
            }

            if (product.Stock < 0)
            {
                errorMessage = "Stock cannot be negative.";
                return Task.FromResult(false);
            }

            return Task.FromResult(true);
        }
    }
}
