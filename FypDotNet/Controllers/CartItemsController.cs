using FypDotNet.AddModels.AddEntites;
using FypDotNet.Models;
using FypDotNet.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace FypDotNet.Controllers
{
    //[Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class CartItemsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CartItemsController(ApplicationDbContext context)
        {
            _context = context;
        }
        // GET: api/<CartItemsController>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Cartitem>>> GetCartItems()
        {
            return await _context.Cartitems
                .Include(ss => ss.ShoppingSession)
                .Include(p => p.Product)
                .ToListAsync();
        }

        // GET api/<CartItemsController>/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Cartitem>> GetCartItem(int id)
        {
            var cartItem = await _context.Cartitems
                .Include(ci => ci.ShoppingSession)
                .Include(ci => ci.Product)
                .FirstOrDefaultAsync(ci => ci.CartItemId == id);

            if (cartItem == null)
            {
                return NotFound();
            }

            return cartItem;
        }


        // POST api/<CartItemsController>
        [HttpPost]
        public async Task<IActionResult> CreateCartItem([FromBody] AddCartitem addCartItem)
        {
            if (addCartItem == null)
            {
                return BadRequest("Cart item data is required.");
            }

            // Validate related entities exist
            var shoppingSession = await _context.ShoppingSessions.FindAsync(addCartItem.SessionId);
            if (shoppingSession == null)
            {
                return NotFound($"Shopping session with ID {addCartItem.SessionId} not found.");
            }

            var product = await _context.Products.FindAsync(addCartItem.ProductId);
            if (product == null)
            {
                return NotFound($"Product with ID {addCartItem.ProductId} not found.");
            }

            // Create a new CartItem
            var cartItem = new Cartitem()
            {
                Quantity = addCartItem.Quantity,
                SubTotal = addCartItem.Quantity * product.Price, // Assuming you have a Price property in Product
                AddedAt = DateTime.UtcNow,
                SessionId = addCartItem.SessionId,
                ShoppingSession = shoppingSession,
                ProductId = addCartItem.ProductId,
                Product = product
            };

            // Add the new CartItem to the context
            _context.Cartitems.Add(cartItem);
            await _context.SaveChangesAsync();

            // Return a Created response with the new CartItem
            return CreatedAtAction(nameof(GetCartItem), new { id = cartItem.CartItemId }, cartItem);
        }


        // PUT api/<CartItemsController>/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCartItem(int id, [FromBody] AddCartitem addCartItem)
        {
            // Validate the incoming DTO
            if (addCartItem == null)
            {
                return BadRequest("Cart item data is required.");
            }

            // Validate related entities exist
            var shoppingSession = await _context.ShoppingSessions.FindAsync(addCartItem.SessionId);
            var product = await _context.Products.FindAsync(addCartItem.ProductId);

            if (shoppingSession == null || product == null)
            {
                return BadRequest("Invalid SessionId or ProductId.");
            }

            // Retrieve the existing cart item from the database
            var existingCartItem = await _context.Cartitems.FindAsync(id);
            if (existingCartItem == null)
            {
                return NotFound($"Cart item with ID {id} not found.");
            }

            // Update the properties of the existing cart item
            existingCartItem.Quantity = addCartItem.Quantity;
            existingCartItem.SubTotal = addCartItem.Quantity * product.Price; // Assuming you have a Price property in Product
            existingCartItem.SessionId = addCartItem.SessionId;
            existingCartItem.ProductId = addCartItem.ProductId;
            existingCartItem.AddedAt = DateTime.UtcNow; // Optional: Update AddedAt if needed

            // Save changes to the database
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CartItemExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // Helper method to check if a cart item exists
       

        // DELETE api/<CartItemsController>/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCartItem(int id)
        {
            var cartItem = await _context.Cartitems.FindAsync(id);
            if (cartItem == null)
            {
                return NotFound();
            }

            _context.Cartitems.Remove(cartItem);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool CartItemExists(int id)
        {
            return _context.Cartitems.Any(e => e.CartItemId == id);
        }
    }

}