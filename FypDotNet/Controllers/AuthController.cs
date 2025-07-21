using FypDotNet.Models;
using FypDotNet.Models.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace FypDotNet.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly JwtSettings _Jwt;
        private readonly ApplicationDbContext _context;

        public AuthController(JwtSettings config, ApplicationDbContext context)
        {
            _Jwt = config;
            _context = context;
        }

        [HttpPost("token")]
        public IActionResult GenerateToken([FromBody] LoginModel request)
        {
            // Dummy user validation – replace with your real user authentication logic
            var user = _context.Users.SingleOrDefault(u => u.Mail == request.Username && u.Password == request.Password);

            if (user == null)
            {
                return Unauthorized(new { message = "Invalid credentials" });
            }

            var claims = new[]
            {
        new Claim(JwtRegisteredClaimNames.Sub, user.Mail),
        new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
        new Claim(ClaimTypes.Name, user.Name),
        new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString())
    };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_Jwt.key));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _Jwt.Issuer,
                audience: _Jwt.Audience,
                claims: claims,
                expires: DateTime.Now.AddMinutes(_Jwt.ExpiryInMinutes),
                signingCredentials: creds
            );

            return Ok(new
            {
                Token = new JwtSecurityTokenHandler().WriteToken(token),
                RefreshToken = GenerateRefreshToken(),
                User = new
                {
                    Id = user.UserId,
                    name = user.Name,
                    Email = user.Mail,
                    // Include other user properties you need
                    //Roles = user.Roles, // If you have roles
                    //ProfilePicture = user.ProfileImageUrl // Example additional field
                }
            });
        }


        private string GenerateRefreshToken()
        {
            var randomNumber = new byte[32];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomNumber);
            return Convert.ToBase64String(randomNumber);
        }



        //[HttpPost("register")]
        //public async Task<IActionResult> Register([FromBody] RegisterUser model)
        //{
        //    // 1. Validate the request model
        //    if (!ModelState.IsValid)
        //    {
        //        return BadRequest(ModelState);
        //    }

        //    // 2. Check if user already exists
        //    if (await _context.Users.AnyAsync(u => u.Mail == model.mail))
        //    {
        //        return Conflict(new { message = "Email already registered" });
        //    }

        //    // 3. Create new user entity
        //    var user = new User
        //    {
        //        Name = model.name,
        //        Mail = model.mail,
        //        Password = (model.password), // Always hash passwords!
        //        CreatedAt = DateTime.UtcNow,
        //        UpdatedAt = DateTime.UtcNow,
        //        // Add other required fields as needed
        //    };

        //    // 4. Save to database
        //    try
        //    {
        //        _context.Users.Add(user);
        //        await _context.SaveChangesAsync();

        //        // 5. Generate token for immediate login after registration
        //        var claims = new[]
        //        {
        //    new Claim(JwtRegisteredClaimNames.Sub, user.Mail),
        //    new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
        //    new Claim(ClaimTypes.Name, user.Name),
        //    new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString())
        //};

        //        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_Jwt.key));
        //        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        //        var token = new JwtSecurityToken(
        //            issuer: _Jwt.Issuer,
        //            audience: _Jwt.Audience,
        //            claims: claims,
        //            expires: DateTime.Now.AddMinutes(_Jwt.ExpiryInMinutes),
        //            signingCredentials: creds
        //        );

        //        return Ok(new
        //        {
        //            Token = new JwtSecurityTokenHandler().WriteToken(token),
        //            RefreshToken = GenerateRefreshToken(),
        //            //User = new
        //            //{
        //            //    Id = user.UserId,
        //            //    Name = user.Name,
        //            //    Email = user.Mail
        //            //}
        //        });
        //    }
        //    catch (Exception ex)
        //    {
        //        // Log the error (consider using ILogger)
        //        return StatusCode(500, new { message = "Registration failed", error = ex.Message });
        //    }
        //}

        // Add this method to hash passwords
        //private string HashPassword(string password)
        //{
        //    // Use a proper password hashing algorithm like PBKDF2, BCrypt, or Argon2
        //    // Here's a simple example using SHA256 (for demonstration only - use stronger hashing in production)
        //    using var sha256 = SHA256.Create();
        //    var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password + _Jwt.key)); // Adding salt
        //    return Convert.ToBase64String(hashedBytes);
        //}
    }
}

