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
    public class CategoryController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        public CategoryController(ApplicationDbContext context)
        {
            _context = context;
        }
        private static List<Category> Categories = new List<Category>();

        // GET: api/<CategoryController>
        [HttpGet]

        public async Task<IActionResult> GetAll()
        {
            // Retrieve all categories along with their associated products
            var categories = await _context.Categories
                .Include(c => c.Products) // Eager load the Products associated with each Category
                .ToListAsync();

            if (categories == null || !categories.Any())
            {
                return NotFound("Categories not found.");
            }

            return Ok(categories);
        }
      
        // GET api/<CategoryController>/5
        [HttpGet("{id}")]

        public async Task<ActionResult<Category>> GetCategory(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null)
            {
                return NotFound($"Category with ID {id} not found.");
            }
            return Ok(category);
        }
     
        // POST api/<CategoryController>
        [HttpPost]
        public async Task<IActionResult> AddCategory([FromBody] List<AddCategory> addCategories)
        {
            if (addCategories == null || !addCategories.Any())
            {
                return BadRequest("At least one category is required.");
            }

            var categories = addCategories.Select(ac => new Category
            {
                Name = ac.Name,
                Description = ac.Description,
                CreatedAt = ac.CreatedAt,
                UpdatedAt = ac.UpdatedAt
            }).ToList();

            _context.Categories.AddRange(categories);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetCategory), new { id = categories[0].CategoryId }, categories);
        }
        // PUT api/<CategoryController>/5
        [HttpPut("{id}")]
            public async Task<IActionResult> UpdateCategories(int id, [FromBody] List<AddCategory> updatedCategories)
            {
                if (updatedCategories == null || updatedCategories.Count == 0)
                {
                    return BadRequest("At least one category is required.");
                }

                foreach (var updatedCategory in updatedCategories)
                {
                    

                    var existingCategory = await _context.Categories.FindAsync(id);
                    if (existingCategory != null)
                    {
                    existingCategory.Name = updatedCategory.Name;
                    existingCategory.Description = updatedCategory.Description;
                    existingCategory.UpdatedAt = updatedCategory.UpdatedAt;
                    
                    }
                }

                await _context.SaveChangesAsync();

                return Ok($"Category with ID {id} updated successfully.");
            }

            // DELETE api/<CategoryController>/5
            [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            var category = await _context.Categories.FindAsync(id);

            if (category == null)
            {
                return NotFound("Category not found.");
            }
          
            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();

            return Ok($"Category with ID {id} deleted successfully.");
        }
    }
    }

