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
    public class InventoriesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public InventoriesController(ApplicationDbContext context)
        {
            _context = context;
        }
        // GET: api/<InventoriesController>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Inventory>>> GetInventories()
        {
            return await _context.Inventories.Include(i => i.Product).ToListAsync();
        }

        // GET api/<InventoriesController>/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Inventory>> GetInventory(int id)
        {
            var inventory = await _context.Inventories.Include(i => i.Product)
                .FirstOrDefaultAsync(i => i.InventoryId == id);

            if (inventory == null)
            {
                return NotFound();
            }

            return inventory;
        }


        // POST api/<InventoriesController>
        [HttpPost]
        // public async Task<ActionResult<Inventory>> PostInventory(Inventory inventory)
        public async Task<IActionResult> CreateInventory([FromBody] AddInventory addInventory)
        {
            if (addInventory == null)
            {
                return BadRequest("Inventory data is required.");
            }

            // Validate ProductId
            var productExists = await _context.Products.AnyAsync(p => p.ProductId == addInventory.ProductId);
            if (!productExists)
            {
                return BadRequest("Invalid ProductId.");
            }

            // Create a new inventory item
            var inventory = new Inventory
            {
                Quantity = addInventory.Quantity,
                LastRestock = DateTime.UtcNow,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                ProductId = addInventory.ProductId // Link to the correct product using the ProductId
            };

            _context.Inventories.Add(inventory);
            await _context.SaveChangesAsync();

            // Return the created inventory (you may want to return a DTO instead of the entity)
            return CreatedAtAction(nameof(GetInventory), new { id = inventory.InventoryId }, inventory);
        }

        // PUT api/<InventoriesController>/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutInventory(int id, [FromBody] AddInventory updatedInventory)
        {
            // Retrieve the existing inventory from the database
            var inventory = await _context.Inventories.FindAsync(id);
            if (inventory == null)
            {
                return NotFound($"Inventory with ID {id} not found.");
            }

            // Check if the ProductId exists
            if (!ProductExists(updatedInventory.ProductId))
            {
                return BadRequest("Invalid ProductId.");
            }

            // Update properties
            inventory.Quantity = updatedInventory.Quantity;
            inventory.LastRestock = updatedInventory.LastRestock;
            inventory.ProductId = updatedInventory.ProductId; // Ensure ProductId is updated if necessary
            inventory.UpdatedAt = DateTime.UtcNow; // Update the timestamp

            // Save changes to the database
            await _context.SaveChangesAsync();

            return Ok($"Inventory with ID {id} updated successfully.");
        }
        // Helper method to check if the inventory exists

        // DELETE api/<InventoriesController>/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteInventory(int id)
        {
            var inventory = await _context.Inventories.FindAsync(id);
            if (inventory == null)
            {
                return NotFound();
            }

            _context.Inventories.Remove(inventory);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool InventoryExists(int id)
        {
            return _context.Inventories.Any(e => e.InventoryId == id);
        }

        private bool ProductExists(int productId)
        {
            return _context.Products.Any(e => e.ProductId == productId);
        }
    }
}