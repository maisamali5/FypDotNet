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
    public class SessionsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public SessionsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/<SessionsController>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<SessionEvent>>> GetSessionEvents()
        {
            return await _context.SessionEvents
                .Include(se => se.ShoppingSession)
                .Include(se => se.Product)
                .ToListAsync();
        }

        // GET api/<SessionsController>/5
        [HttpGet("{id}")]
        public async Task<ActionResult<SessionEvent>> GetSessionEvent(int id)
        {
            var sessionEvent = await _context.SessionEvents
                .Include(se => se.ShoppingSession)
                .Include(se => se.Product)
                .FirstOrDefaultAsync(se => se.EventId == id);

            if (sessionEvent == null)
            {
                return NotFound();
            }

            return sessionEvent;
        }

        // POST api/<SessionsController>
        [HttpPost]
        public async Task<IActionResult> CreateSessionEvent([FromBody] AddSessionEvent addSessionEvent)
        {
            if (addSessionEvent == null)
            {
                return BadRequest("Session event data is required.");
            }

            // Check if the ShoppingSession exists
            var shoppingSession = await _context.ShoppingSessions.FindAsync(addSessionEvent.SessionId);
            if (shoppingSession == null)
            {
                return NotFound($"Shopping session with ID {addSessionEvent.SessionId} not found.");
            }

            // Check if the Product exists
            var product = await _context.Products.FindAsync(addSessionEvent.ProductId);
            if (product == null)
            {
                return NotFound($"Product with ID {addSessionEvent.ProductId} not found.");
            }

            // Create a new SessionEvent
            var sessionEvent = new SessionEvent()
            {
                EventType = addSessionEvent.EventType,
                EventTime = addSessionEvent.EventTime,
                SessionId = addSessionEvent.SessionId,
                ShoppingSession = shoppingSession,
                ProductId = addSessionEvent.ProductId,
                Product = product
            };

            // Add the new SessionEvent to the context
            _context.SessionEvents.Add(sessionEvent);
            await _context.SaveChangesAsync();

            // Return a Created response with the new SessionEvent
            return CreatedAtAction(nameof(GetSessionEvent), new { id = sessionEvent.EventId }, sessionEvent);
        }

        // PUT api/<SessionsController>/5
        [HttpPut("{id}")]
     public async Task<IActionResult> PutSessionEvent(int id, [FromBody] AddSessionEvent addSessionEvent)
{
    // Validate the incoming DTO
    if (addSessionEvent == null)
    {
        return BadRequest("Session event data is required.");
    }

    // Validate related entities exist
    var shoppingSession = await _context.ShoppingSessions.FindAsync(addSessionEvent.SessionId);
    var product = await _context.Products.FindAsync(addSessionEvent.ProductId);

    if (shoppingSession == null || product == null)
    {
        return BadRequest("Invalid SessionId or ProductId.");
    }

    // Retrieve the existing session event from the database
    var existingSessionEvent = await _context.SessionEvents.FindAsync(id);
    if (existingSessionEvent == null)
    {
        return NotFound($"Session event with ID {id} not found.");
    }

    // Update the properties of the existing session event
    existingSessionEvent.EventType = addSessionEvent.EventType;
    existingSessionEvent.EventTime = addSessionEvent.EventTime;
    existingSessionEvent.SessionId = addSessionEvent.SessionId;
    existingSessionEvent.ProductId = addSessionEvent.ProductId;

    // Save changes to the database
    try
    {
        await _context.SaveChangesAsync();
    }
    catch (DbUpdateConcurrencyException)
    {
        if (!SessionEventExists(id))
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

// Helper method to check if a session event exists

        // DELETE api/<SessionsController>/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSessionEvent(int id)
        {
            var sessionEvent = await _context.SessionEvents.FindAsync(id);
            if (sessionEvent == null)
            {
                return NotFound();
            }

            _context.SessionEvents.Remove(sessionEvent);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool SessionEventExists(int id)
        {
            return _context.SessionEvents.Any(e => e.EventId == id);
        }
    }
}
