using ProductService.Entites;

namespace ProductService.Interfaces
{
    public interface IProductRepository
    {
        Task<IEnumerable<Product>> GetAllProductsAsync();
        Task<Product> GetProductByIdAsync(int id);
        Task AddProduct(Product product);
        Task DeleteProductAsync(int id);
        Task<Product> UpdateProduct(Product product);
        Task UpdateStockAsync(int productId, int quantity);
        Task<int> GetStockAsync(int productId);
    }
}
