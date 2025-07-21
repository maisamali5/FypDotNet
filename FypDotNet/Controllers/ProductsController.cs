using FypDotNet.Models.Entities;
using FypDotNet.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FypDotNet.AddModels.AddEntites;
using Microsoft.AspNetCore.Authorization;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace FypDotNet.Controllers
{
    //[Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        public ProductsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Products
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Product>>> GetProducts()
        {
            // Retrieve all products along with their associated category and inventories
            var products = await _context.Products
                .Include(p => p.Category) // Eager load the Category associated with each Product
                .Include(p => p.Inventories) // Eager load the Inventories associated with each Product
                .ToListAsync();

            if (products == null || !products.Any())
            {
                return NotFound("No products found.");
            }

            return Ok(products);
        }

        //public async Task<ActionResult<IEnumerable<Product>>> GetPaymentMethods()
        //{
        //    return await _context.Products.Include(pm => pm.Category).ToListAsync();
        //}



        // GET api/<ProductsController>/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Product>> GetProduct(int id)
        {
            // Retrieve a product by ID along with its associated category and inventories
            var product = await _context.Products
                .Include(p => p.Category) // Eager load the Category
                .Include(p => p.Inventories) // Eager load the Inventories
                .FirstOrDefaultAsync(p => p.ProductId == id);

            if (product == null)
            {
                return NotFound($"Product with ID {id} not found.");
            }

            return Ok(product);
        }
        

        // POST api/<ProductsController>
        [HttpPost]
        public async Task<IActionResult> CreateProduct([FromBody] AddProduct addProduct)
        {
            if (addProduct == null)
            {
                return BadRequest("Product data is required.");
            }

            // Validate CategoryId
            var categoryExists = await _context.Categories.AnyAsync(c => c.CategoryId == addProduct.CategoryId);
            if (!categoryExists)
            {
                return BadRequest("Invalid CategoryId");
            }

            // Create a new product and associate it with the category
            var product = new Product
            {
                ProductName = addProduct.ProductName,
                Description = addProduct.Description,
                Price = addProduct.Price,
                StockQuantity = addProduct.StockQuantity,
                CreatedAt = DateTime.UtcNow,
              
                CategoryId = addProduct.CategoryId // Link to the correct category using the CategoryId
            };

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            // Return the created product (you may want to return a DTO instead of the entity)
            return CreatedAtAction(nameof(GetProducts), new { id = product.ProductId }, product);
        }

        // PUT api/<ProductsController>/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutProduct(int id, [FromBody] AddProduct updatedProduct)
        {
            // Retrieve the existing product from the database
            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound($"Product with ID {id} not found.");
            }

            // Update properties
            product.ProductName = updatedProduct.ProductName;
            product.Description = updatedProduct.Description;
            product.Price = updatedProduct.Price;
            product.StockQuantity = updatedProduct.StockQuantity;
            product.CategoryId = updatedProduct.CategoryId; // Assuming CategoryId is being updated
            product.UpdatedAt = DateTime.UtcNow;

            // Save changes to the database
            await _context.SaveChangesAsync();

            return Ok($"Product with ID {id} updated successfully.");
        }


        // DELETE api/<ProductsController>/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound();
            }

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool ProductExists(int id)
        {
            return _context.Products.Any(e => e.ProductId == id);
        }
    }
}

