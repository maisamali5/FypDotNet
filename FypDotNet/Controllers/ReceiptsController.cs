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
    public class ReceiptsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ReceiptsController(ApplicationDbContext context)
        {
            _context = context;
        }
        // GET: api/<ReceiptsController>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Receipt>>> GetReceipts()
        {
            return await _context.Receipts.Include(r => r.Transaction).ToListAsync();
        }

        // GET api/<ReceiptsController>/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Receipt>> GetReceipt(int id)
        {
            var receipt = await _context.Receipts.Include(r => r.Transaction)
                .FirstOrDefaultAsync(r => r.ReceiptId == id);

            if (receipt == null)
            {
                return NotFound();
            }

            return receipt;
        }

        // POST api/<ReceiptsController>
        [HttpPost]
        public async Task<IActionResult> PostReceipt([FromBody] AddReceipt addReceipt)
        {
            // Check if the TransactionId exists
            if (!TransactionExists(addReceipt.TransactionId))
            {
                return BadRequest("Invalid TransactionId.");
            }

            // Create a new Receipt object
            var receipt = new Receipt
            {
                Amount = addReceipt.Amount,
                ReceiptDate = addReceipt.ReceiptDate,
                CreatedAt = DateTime.UtcNow, // Set CreatedAt
                UpdatedAt = DateTime.UtcNow, // Set UpdatedAt
                TransactionId = addReceipt.TransactionId // Set the foreign key
            };

            _context.Receipts.Add(receipt);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetReceipt), new { id = receipt.ReceiptId }, receipt);
        }

        // PUT api/<ReceiptsController>/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutReceipt(int id, [FromBody] AddReceipt updatedReceipt)
        {
            // Retrieve the existing receipt from the database
            var receipt = await _context.Receipts.FindAsync(id);
            if (receipt == null)
            {
                return NotFound($"Receipt with ID {id} not found.");
            }

            // Update properties
            receipt.Amount = updatedReceipt.Amount;
            receipt.ReceiptDate = updatedReceipt.ReceiptDate;
            receipt.TransactionId = updatedReceipt.TransactionId; // Assuming TransactionId is being updated
            receipt.UpdatedAt = DateTime.UtcNow;

            // Save changes to the database
            await _context.SaveChangesAsync();

            return Ok($"Receipt with ID {id} updated successfully.");
        }


        // DELETE api/<ReceiptsController>/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteReceipt(int id)
        {
            var receipt = await _context.Receipts.FindAsync(id);
            if (receipt == null)
            {
                return NotFound();
            }

            _context.Receipts.Remove(receipt);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool TransactionExists(int transactionId)
        {
            return _context.Transactions.Any(e => e.TransactionId == transactionId);
        }
    }
}