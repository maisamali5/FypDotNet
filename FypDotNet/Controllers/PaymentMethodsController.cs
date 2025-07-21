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
    public class PaymentMethodsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public PaymentMethodsController(ApplicationDbContext context)
        {
            _context = context;
        }
        // GET: api/<PaymentMethodsController>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PaymentMethod>>> GetPaymentMethods()
        {
            return await _context.PaymentMethods.Include(pm => pm.User).ToListAsync();
        }

        // GET api/<PaymentMethodsController>/5
        [HttpGet("{id}")]
        public async Task<ActionResult<PaymentMethod>> GetPaymentMethod(int id)
        {
            var paymentMethod = await _context.PaymentMethods.Include(pm => pm.User)
                .FirstOrDefaultAsync(pm => pm.PaymentMethodId == id);

            if (paymentMethod == null)
            {
                return NotFound();
            }

            return paymentMethod;
        }

        // POST api/<PaymentMethodsController>
        [HttpPost]
        public async Task<IActionResult> CreatePaymentMethod([FromBody] AddPaymentMethod addPaymentMethod)
        {
            if (addPaymentMethod == null)
            {
                return BadRequest("PaymentMethod data is required.");
            }

            // Validate UserId
            var userExists = await _context.Users.AnyAsync(u => u.UserId == addPaymentMethod.UserId);
            if (!userExists)
            {
                return BadRequest("Invalid UserId");
            }

            var paymentMethod = new PaymentMethod()
            {
                CardNumber = addPaymentMethod.CardNumber,
                ExpiryDate = addPaymentMethod.ExpiryDate,
                CVV = addPaymentMethod.CVV,
                BillingAddress = addPaymentMethod.BillingAddress,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                UserId = addPaymentMethod.UserId // Ensure this is valid
            };

            _context.PaymentMethods.Add(paymentMethod);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetPaymentMethod), new { id = paymentMethod.PaymentMethodId }, paymentMethod);
        }

        // PUT api/<PaymentMethodsController>/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePaymentMethod(int id, [FromBody] AddPaymentMethod updatedPaymentMethod)
        {
            var paymentMethod = await _context.PaymentMethods.FindAsync(id);
            if (paymentMethod == null)
            {
                return NotFound($"Payment method with ID {id} not found.");
            }

            paymentMethod.CardNumber = updatedPaymentMethod.CardNumber;
            paymentMethod.ExpiryDate = updatedPaymentMethod.ExpiryDate;
            paymentMethod.CVV = updatedPaymentMethod.CVV;
            paymentMethod.BillingAddress = updatedPaymentMethod.BillingAddress;
            paymentMethod.UpdatedAt = DateTime.UtcNow;
            paymentMethod.UserId = updatedPaymentMethod.UserId;

            await _context.SaveChangesAsync();

            return Ok($"Payment method with ID {id} updated successfully.");
        }

   
        


        // DELETE api/<PaymentMethodsController>/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePaymentMethod(int id)
        {
            var paymentMethod = await _context.PaymentMethods.FindAsync(id);
            if (paymentMethod == null)
            {
                return NotFound();
            }

            _context.PaymentMethods.Remove(paymentMethod);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool PaymentMethodExists(int id)
        {
            return _context.PaymentMethods.Any(e => e.PaymentMethodId == id);
        }
    }
}

