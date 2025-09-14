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

    }
}

