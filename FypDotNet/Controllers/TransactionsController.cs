using FypDotNet.AddModels.AddEntites;
using FypDotNet.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Transactions;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace FypDotNet.Controllers
{
    //[Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class TransactionsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public TransactionsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/<TransactionsController>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Transaction>>> GetTransactions()
        {
            var transaction = await _context.Transactions
                .Include(t => t.ShoppingSession)
                .Include(t => t.PaymentMethod)
                .Include(t => t.Receipts)
                .ToListAsync();
            return Ok(transaction);
        }
        // GET api/<TransactionsController>/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Transaction>> GetTransaction(int id)
        {
            var transaction = await _context.Transactions
                .Include(t => t.ShoppingSession)
                .Include(t => t.PaymentMethod)
                .Include(t => t.Receipts)
                .FirstOrDefaultAsync(t => t.TransactionId == id);

            if (transaction == null)
            {
                return NotFound();
            }

            return Ok(transaction);
        }

        // POST api/<TransactionsController>
        [HttpPost]
        // public async Task<ActionResult<Transaction>> PostTransaction(Transaction transaction)
        public async Task<IActionResult> CreateTransaction([FromBody] AddTransaction addTransaction)
        {
            if (addTransaction == null)
            {
                return BadRequest("Transaction data is required.");
            }

            var shoppingSession = await _context.ShoppingSessions.FindAsync(addTransaction.SessionId);
            if (shoppingSession == null)
            {
                return NotFound($"Shopping session with ID {addTransaction.SessionId} not found.");
            }

            var paymentMethod = await _context.PaymentMethods.FindAsync(addTransaction.PaymentMethodId);
            if (paymentMethod == null)
            {
                return NotFound($"Payment method with ID {addTransaction.PaymentMethodId} not found.");
            }

            var transaction = new Models.Entities.Transaction()
            {
                Amount = addTransaction.Amount,
                PaymentStatus = addTransaction.PaymentStatus,
                PaymentTime = DateTime.UtcNow,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                SessionId = addTransaction.SessionId,
                ShoppingSession = shoppingSession,
                PaymentMethodId = addTransaction.PaymentMethodId,
              //  PaymentMethod = paymentMethod,
                // Receipts can be added here if needed
            };

            _context.Transactions.Add(transaction);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetTransaction), new { id = transaction.TransactionId }, transaction);
        }


        // PUT api/<TransactionsController>/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutTransaction(int id, AddTransaction addTransaction)
        {
            // Validate the incoming DTO
            if (addTransaction == null)
            {
                return BadRequest("Transaction data is required.");
            }

            // Validate related entities exist
            var session = await _context.ShoppingSessions.FindAsync(addTransaction.SessionId);
            var paymentMethod = await _context.PaymentMethods.FindAsync(addTransaction.PaymentMethodId);

            if (session == null || paymentMethod == null)
            {
                return BadRequest("Invalid SessionId or PaymentMethodId");
            }

            // Retrieve the existing transaction from the database
            var existingTransaction = await _context.Transactions.FindAsync(id);
            if (existingTransaction == null)
            {
                return NotFound($"Transaction with ID {id} not found.");
            }

            // Update the properties of the existing transaction
            existingTransaction.Amount = addTransaction.Amount;
            existingTransaction.PaymentStatus = addTransaction.PaymentStatus;
            existingTransaction.SessionId = addTransaction.SessionId;
            existingTransaction.PaymentMethodId = addTransaction.PaymentMethodId;
            existingTransaction.UpdatedAt = DateTime.UtcNow;

            // Save changes to the database
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TransactionExists(id))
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

        // DELETE api/<TransactionsController>/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTransaction(int id)
        {
            var transaction = await _context.Transactions.FindAsync(id);
            if (transaction == null)
            {
                return NotFound();
            }

            _context.Transactions.Remove(transaction);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool TransactionExists(int id)
        {
            return _context.Transactions.Any(e => e.TransactionId == id);
        }
    }
}
