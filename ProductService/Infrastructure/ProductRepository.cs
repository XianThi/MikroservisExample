using Microsoft.EntityFrameworkCore;
using ProductService.Data;
using ProductService.Entites;
using ProductService.Interfaces;

namespace ProductService.Infrastructure
{
    public class ProductRepository : IProductRepository
    {
        private readonly ProductDbContext _context;

        public ProductRepository(ProductDbContext context)
        {
            _context = context;
        }

        public Task AddProduct(Product product)
        {
            _context.Products.Add(product);
            return _context.SaveChangesAsync();
        }

        public Task DeleteProductAsync(int id)
        {
            _context.Products.Remove(new Product { Id = id });
            return _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Product>> GetAllProductsAsync()
        {
            return await _context.Products.ToListAsync();
        }

        public async Task<Product> GetProductByIdAsync(int id)
        {
            return await _context.Products.FirstOrDefaultAsync(x=>x.Id==id);
        }

        public async Task<Product> UpdateProduct(Product product)
        {
            _context.Products.Update(product);
            return await _context.SaveChangesAsync().ContinueWith(t => product);
        }
    }
}
