using Microsoft.EntityFrameworkCore;
using RepositoryPatternDemo.Data;
using RepositoryPatternDemo.Models;
using RepositoryPatternDemo.DTOs; // Make sure to add this using!
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RepositoryPatternDemo.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly AppDbContext _context;

        public ProductRepository(AppDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Product> GetAllProducts()
        {
            return _context.Products.ToList();
        }

        public Product GetProductById(int id)
        {
            return _context.Products.Find(id);
        }

        public void AddProduct(Product product)
        {
            _context.Products.Add(product);
            _context.SaveChanges();
        }

        public void UpdateProduct(Product product)
        {
            _context.Entry(product).State = EntityState.Modified;
            _context.SaveChanges();
        }

        public void DeleteProduct(int id)
        {
            var product = _context.Products.Find(id);
            if (product != null)
            {
                _context.Products.Remove(product);
                _context.SaveChanges();
            }
        }

        public async Task<bool> UpdateProductAsync(int id, ProductDTO updatedProduct)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
                return false;

            if (!string.IsNullOrEmpty(updatedProduct.Name))
                product.Name = updatedProduct.Name;

            if (updatedProduct.Price.HasValue)
                product.Price = updatedProduct.Price.Value;

            await _context.SaveChangesAsync();
            return true;
        }
    }
}
