using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using NutriViet_XML.Data;
using NutriViet_XML.Models;
using NutriViet_XML.DTOs;
using NutriViet_XML.Helpers;

namespace NutriViet_XML.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FoodsController : ControllerBase
    {
        private readonly NutriViet_XMLDbContext _context;

        public FoodsController(NutriViet_XMLDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetFoods()
        {
            var foods = await _context.Foods.Select(f => new FoodDto
            {
                Id = f.Id, CategoryId = f.CategoryId, Name = f.Name, Price = f.Price,
                Calories = f.Calories, IsAvailable = f.IsAvailable,
                ImageUrl = FoodImageCatalog.HasImage(f.Name) ? FoodImageCatalog.GetImageUrl(f.Name) : f.ImageUrl,
                Protein = f.Protein, Carbs = f.Carbs, Fat = f.Fat, CategoryName = f.Category.Name
            }).ToListAsync();
            return Ok(foods);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetFood(int id)
        {
            var f = await _context.Foods.FindAsync(id);
            if (f == null) return NotFound();
            return Ok(new FoodDto {
                Id = f.Id, CategoryId = f.CategoryId, Name = f.Name, Price = f.Price,
                Calories = f.Calories, IsAvailable = f.IsAvailable,
                ImageUrl = FoodImageCatalog.HasImage(f.Name) ? FoodImageCatalog.GetImageUrl(f.Name) : f.ImageUrl,
                Description = f.Description, Protein = f.Protein, Carbs = f.Carbs,
                Fat = f.Fat, Ingredients = f.Ingredients, Allergens = f.Allergens
            });
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> CreateFood(CreateFoodDto dto)
        {
            var f = new Food
            {
                CategoryId = dto.CategoryId,
                Name = dto.Name.Trim(),
                Price = dto.Price,
                Calories = dto.Calories,
                IsAvailable = dto.IsAvailable,
                ImageUrl = string.IsNullOrWhiteSpace(dto.ImageUrl) ? FoodImageCatalog.GetImageUrl(dto.Name) : dto.ImageUrl.Trim(),
                Description = string.IsNullOrWhiteSpace(dto.Description) ? "Món ăn EatClean dinh dưỡng NutriBite" : dto.Description.Trim(),
                Protein = dto.Protein,
                Carbs = dto.Carbs,
                Fat = dto.Fat,
                Ingredients = string.IsNullOrWhiteSpace(dto.Ingredients) ? "Nguyên liệu tươi sạch, chuẩn EatClean" : dto.Ingredients.Trim(),
                Allergens = string.IsNullOrWhiteSpace(dto.Allergens) ? "Không có" : dto.Allergens.Trim()
            };
            _context.Foods.Add(f);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetFood), new { id = f.Id }, f);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> UpdateFood(int id, CreateFoodDto dto)
        {
            var f = await _context.Foods.FindAsync(id);
            if (f == null) return NotFound();
            f.CategoryId = dto.CategoryId;
            f.Name = dto.Name.Trim();
            f.Price = dto.Price;
            f.Calories = dto.Calories;
            f.IsAvailable = dto.IsAvailable;
            f.ImageUrl = string.IsNullOrWhiteSpace(dto.ImageUrl) ? FoodImageCatalog.GetImageUrl(dto.Name) : dto.ImageUrl.Trim();
            f.Description = string.IsNullOrWhiteSpace(dto.Description) ? "Món ăn EatClean dinh dưỡng NutriBite" : dto.Description.Trim();
            f.Protein = dto.Protein;
            f.Carbs = dto.Carbs;
            f.Fat = dto.Fat;
            if (!string.IsNullOrWhiteSpace(dto.Ingredients)) f.Ingredients = dto.Ingredients.Trim();
            if (!string.IsNullOrWhiteSpace(dto.Allergens)) f.Allergens = dto.Allergens.Trim();
            f.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> DeleteFood(int id)
        {
            var f = await _context.Foods.FindAsync(id);
            if (f == null) return NotFound();
            _context.Foods.Remove(f);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
