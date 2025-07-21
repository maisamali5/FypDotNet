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
    public class UserImagesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        public UserImagesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/<UserImagesController>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var images = await _context.UserImages
                .Include(ui => ui.User)
                .ToListAsync();

            if (!images.Any())
                return NotFound("No user images found.");

            return Ok(images);
        }
        // GET api/<UserImagesController>/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var image = await _context.UserImages
                .Include(ui => ui.User)
                .FirstOrDefaultAsync(ui => ui.UserImageId == id);

            if (image == null)
                return NotFound($"User image with ID {id} not found.");

            return Ok(image);
        }

        // POST api/<UserImagesController>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] AddUserImage addImage)
        {
            if (addImage == null)
                return BadRequest("Image data is required.");

            var user = await _context.Users.FindAsync(addImage.UserId);
            if (user == null)
                return NotFound($"User with ID {addImage.UserId} not found.");

            var newImage = new UserImages
            {
                ImageUrl = addImage.ImageUrl,
                UploadedAt = addImage.UploadedAt,
                UserId = addImage.UserId
            };

            _context.UserImages.Add(newImage);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = newImage.UserImageId }, newImage);
        }

        // PUT api/<UserImagesController>/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] AddUserImage updatedImage)
        {
            var image = await _context.UserImages.FindAsync(id);
            if (image == null)
                return NotFound($"User image with ID {id} not found.");

            image.ImageUrl = updatedImage.ImageUrl;
            image.UploadedAt = updatedImage.UploadedAt;
            image.UserId = updatedImage.UserId;

            await _context.SaveChangesAsync();

            return Ok($"User image with ID {id} updated successfully.");
        }

        // DELETE api/<UserImagesController>/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var image = await _context.UserImages.FindAsync(id);
            if (image == null)
                return NotFound($"User image with ID {id} not found.");

            _context.UserImages.Remove(image);
            await _context.SaveChangesAsync();

            return Ok($"User image with ID {id} deleted successfully.");
        }
    }
}
