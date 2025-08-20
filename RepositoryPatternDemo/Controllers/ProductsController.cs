using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RepositoryPatternDemo.DTOs;
using RepositoryPatternDemo.Models;
using RepositoryPatternDemo.Repositories;
using System.Collections.Generic;

namespace RepositoryPatternDemo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IProductRepository _repository;

        public ProductsController(IProductRepository repository)
        {
            _repository = repository;
        }

        // GET: api/products
        [HttpGet]
        public ActionResult<IEnumerable<Product>> GetAll()
        {
            var products = _repository.GetAllProducts();
            return Ok(products);
        }

        // GET: api/products/{id}
        [HttpGet("{id}")]
        public ActionResult<Product> GetById(int id)
        {
            var product = _repository.GetProductById(id);
            if (product == null) return NotFound();
            return Ok(product);
        }

        // POST: api/products
        //[HttpPost]
        //public ActionResult<Product> Create(Product product)
        //{
        //    _repository.AddProduct(product);
        //    return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
        //}
        [HttpPost]
        public ActionResult<Product> CreateProduct([FromBody] ProductDTO productDto)
        {
            var product = new Product
            {
                Name = productDto.Name,
                Price = productDto.Price ?? 0m
            };

            _repository.AddProduct(product);

            return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
        }
        // PUT: api/products/{id}
        //[HttpPut("{id}")]
        //public IActionResult Update(int id, Product product)
        //{
        //    if (id != product.Id) return BadRequest();

        //    _repository.UpdateProduct(product);
        //    return NoContent();
        //}

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProduct(int id, [FromBody] ProductDTO updatedProduct)
        {
            var success = await _repository.UpdateProductAsync(id, updatedProduct);
            if (!success)
                return NotFound();

            return NoContent();
        }



        // DELETE: api/products/{id}
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var product = _repository.GetProductById(id);
            if (product == null) return NotFound();

            _repository.DeleteProduct(id);
            return NoContent();
        }
    }
}
