using ProductService.Entites;
using ProductService.Interfaces;

namespace ProductService.Infrastructure
{
    public class Service : IProductService
    {
        private readonly IProductRepository _productRepository;

        public Service(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public Task AddProduct(Product product)
        {
           return _productRepository.AddProduct(product);
        }

        public Task DeleteProductAsync(int id)
        {
            return _productRepository.DeleteProductAsync(id);
        }

        public async Task<IEnumerable<Product>> GetAllProductsAsync()
        {
            return await _productRepository.GetAllProductsAsync();
        }

        public async Task<Product> GetProductByIdAsync(int id)
        {
            return await _productRepository.GetProductByIdAsync(id);
        }

        public async Task<int> GetStockAsync(int productId)
        {
            return await _productRepository.GetStockAsync(productId);
        }

        public async Task<Product> UpdateProduct(Product product)
        {
            return await _productRepository.UpdateProduct(product);
        }

        public Task UpdateStockAsync(int productId, int quantity)
        {
            return _productRepository.UpdateStockAsync(productId, quantity);
        }
    }
}
