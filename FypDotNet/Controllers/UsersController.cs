using FypDotNet.AddModels.AddEntites;
using FypDotNet.Models;
using FypDotNet.Models.Entities;
using FypDotNet.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Numerics;
using System.Security.Claims;
using System.Text;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace FypDotNet.Controllers
{
    //[Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IEmbeddingService _embeddingService;


        public UsersController(ApplicationDbContext context, IEmbeddingService embedding)
        {
            _context = context;
            _embeddingService = embedding;
        }
        private static List<User> Users = new List<User>();

        // GET: api/<UsersController>
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetAll()
        {
            var users = await _context.Users
                .Include(u => u.PaymentMethods)
                .Include(u => u.ShoppingSessions)
                .Include(u => u.UserImages)

                .ToListAsync();

            if (!users.Any())
            {
                return NotFound("No users found.");
            }

            return Ok(users);
        }

        // GET api/<UsersController>/5
        [HttpGet("{id}")]
        [Authorize]
        public async Task<IActionResult> GetById(int id)
        {
            var user = await _context.Users
                .Include(u => u.PaymentMethods)
                .Include(u => u.ShoppingSessions)
                .Include(u => u.UserImages)
                .FirstOrDefaultAsync(u => u.UserId == id);

            if (user == null)
            {
                return NotFound($"User with ID {id} not found.");
            }

            return Ok(user);
        }

        // POST api/<UsersController>
        [HttpPost]
        public async Task<IActionResult> CreateUser([FromBody] AddUser addUsers)
        {
            if (addUsers == null)
            {
                return BadRequest("User data is required.");
            }
            if (addUsers.FaceEmbedding.Contains(",")) {
                addUsers.FaceEmbedding = addUsers.FaceEmbedding.Split(',')[1];
            }
            // 2. Clean string
            addUsers.FaceEmbedding = addUsers.FaceEmbedding.Trim()
                                     .Replace("\r", "")
                                     .Replace("\n", "");

            float[] emb = _embeddingService.GenerateEmbedding(addUsers.FaceEmbedding);

            var users = new List<User>();
            var user = new User()
            {
                Name = addUsers.Name,
                Mail = addUsers.Mail,
                Password = addUsers.Password,
                PhoneNumber = addUsers.PhoneNumber,
                CreatedAt = addUsers.CreatedAt,
                FaceEmbadding = new Pgvector.Vector(emb)
            };
            users.Add(user);


            _context.Users.AddRange(users);
            await _context.SaveChangesAsync();

            return Created("", users);

        }


        // PUT api/<UsersController>/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUser(int id, [FromBody] AddUser updatedUser)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return NotFound($"User with ID {id} not found.");
            }

            user.Name = updatedUser.Name;
            user.Mail = updatedUser.Mail;
            user.Password = updatedUser.Password;
            user.PhoneNumber = updatedUser.PhoneNumber;
            user.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return Ok($"User with ID {id} updated successfully.");
        }

        // DELETE api/<UsersController>/5
        [HttpDelete("{id}")]
        //[Authorize]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return NotFound($"User with ID {id} not found.");
            }

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();

            return Ok($"User with ID {id} deleted successfully.");
        }
    }
}
