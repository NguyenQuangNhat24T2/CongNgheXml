using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using NutriViet_XML.Data;
using NutriViet_XML.Models;
using NutriViet_XML.DTOs;

namespace NutriViet_XML.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly NutriViet_XMLDbContext _context;

        public CategoriesController(NutriViet_XMLDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetCategories()
        {
            var cats = await _context.FoodCategories.ToListAsync();
            return Ok(cats);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetCategory(int id)
        {
            var cat = await _context.FoodCategories.FindAsync(id);
            if (cat == null) return NotFound();
            return Ok(cat);
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> CreateCategory(CreateFoodCategoryDto dto)
        {
            var cat = new FoodCategory { Name = dto.Name, Description = dto.Description };
            _context.FoodCategories.Add(cat);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetCategory), new { id = cat.Id }, cat);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> UpdateCategory(int id, CreateFoodCategoryDto dto)
        {
            var cat = await _context.FoodCategories.FindAsync(id);
            if (cat == null) return NotFound();
            cat.Name = dto.Name;
            cat.Description = dto.Description;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            var cat = await _context.FoodCategories.FindAsync(id);
            if (cat == null) return NotFound();
            _context.FoodCategories.Remove(cat);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
