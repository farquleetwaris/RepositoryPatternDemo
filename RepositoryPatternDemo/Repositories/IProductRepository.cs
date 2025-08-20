using RepositoryPatternDemo.DTOs;
using RepositoryPatternDemo.Models;
using System.Collections.Generic;

namespace RepositoryPatternDemo.Repositories
{
    public interface IProductRepository
    {
        IEnumerable<Product> GetAllProducts();
        Product GetProductById(int id);
        void AddProduct(Product product);
        void UpdateProduct(Product product);
        void DeleteProduct(int id);
        Task<bool> UpdateProductAsync(int id, ProductDTO updatedProduct);

    }
}
