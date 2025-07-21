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
    public class ShoppingSessionController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ShoppingSessionController(ApplicationDbContext context)
        {
            _context = context;
        }
        // GET: api/<ShoppingSessionController>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var sessions = await _context.ShoppingSessions
                .Include(s => s.User)
                .ToListAsync();

            if (!sessions.Any())
                return NotFound("No shopping sessions found.");

            return Ok(sessions);
         
        }

        // GET api/<ShoppingSessionController>/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var session = await _context.ShoppingSessions
              .Include(s => s.User)
              .SingleOrDefaultAsync(s => s.SessionId == id);

            if (session == null)
                return NotFound($"Shopping session with ID {id} not found.");

            return Ok(session);


        }

        // POST api/<ShoppingSessionController>
        [HttpPost]

        public async Task<IActionResult> CreateSession([FromBody] AddShoppingSession addShoppingSession)
        {
            if (addShoppingSession == null)
            {
                return BadRequest("Session data is required.");
            }

            // Validate UserId
            var userExists = await _context.Users.AnyAsync(u => u.UserId == addShoppingSession.UserId);
            if (!userExists)
            {
                return BadRequest("Invalid UserId");
            }

            var session = new ShoppingSession()
            {
                StartTime = addShoppingSession.StartTime,
                EndTime = addShoppingSession.EndTime,
                TotalAmount = addShoppingSession.TotalAmount,
                Status = addShoppingSession.Status,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                UserId = addShoppingSession.UserId
                // Cartitems, Transaction, SessionEvents are initialized in the ShoppingSession class
            };

            _context.ShoppingSessions.Add(session);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = session.SessionId }, session);
        }


        // PUT api/<ShoppingSessionController>/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateSession(int id, [FromBody] AddShoppingSession updatedSession)
        {
            var session = await _context.ShoppingSessions.FindAsync(id);
            if (session == null)
                return NotFound($"Shopping session with ID {id} not found.");

            session.StartTime = updatedSession.StartTime;
            session.EndTime = updatedSession.EndTime;
            session.TotalAmount = updatedSession.TotalAmount;
            session.Status = updatedSession.Status;
            session.UserId = updatedSession.UserId;
            session.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return Ok($"Shopping session with ID {id} updated successfully.");
        }

        // DELETE api/<ShoppingSessionController>/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSession(int id)
        {
            var session = await _context.ShoppingSessions.FindAsync(id);
            if (session == null)
                return NotFound($"Shopping session with ID {id} not found.");

            _context.ShoppingSessions.Remove(session);
            await _context.SaveChangesAsync();

            return Ok($"Shopping session with ID {id} deleted successfully.");
        }
    }
}
