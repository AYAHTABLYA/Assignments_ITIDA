using Microsoft.AspNetCore.Mvc;
using Task1.Middleware;
using Task1.Models;
namespace Task1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private static readonly List<Product> Products = new List<Product>
        {
            new Product { Id = 1, Name = "Product 1", Price = 10.0m },
            new Product { Id = 2, Name = "Product 2", Price = 20.0m },
            new Product { Id = 3, Name = "Product 3", Price = 30.0m }
        };


        [HttpGet]
        public IActionResult GetProducts()
        {
            return Ok(Products);
        }

        [HttpGet("{id}")]
        public IActionResult GetProduct(int id)
        {
            var product = Products.FirstOrDefault(p => p.Id == id);
            if (product == null)
            {
                 throw new NotFoundException("Product not found."); 
            }
            return Ok(product);
        }
        [HttpPost]
        public IActionResult CreateProduct(Product product)
        {

            if (Products.Any(p => p.Name.Equals(product.Name, StringComparison.OrdinalIgnoreCase)))
            {
                throw new ConflictException("Product with the same name already exists.");
            }

            product.Id=Products.Any() ? Products.Max(p => p.Id) + 1 : 1;
            Products.Add(product);

            return CreatedAtAction(nameof(GetProduct), new { id = product.Id }, product);

        }

        [HttpPut("{id}")]
        public IActionResult UpdateProduct(int id, Product product)
        {
            var existingProduct = Products.FirstOrDefault(p => p.Id == id);
            if (existingProduct == null)
            {
                throw new NotFoundException("Product not found.");
            }

            Products.Remove(existingProduct);
            product.Id = id;
            Products.Add(product);

            return Ok(product);
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteProduct(int id)
        {
            var product = Products.FirstOrDefault(p => p.Id == id);
            if (product == null)
            {
                throw new NotFoundException("Product not found.");
            }
            else
            {

                Products.Remove(product);
                return NoContent();
            }
        }
    } 
    
    }
