using El_3ear.Dtos;
using El_3ear.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace El_3ear.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class FavoriteCategoriesController : ControllerBase
    {
        private readonly IFavoriteCategoryService _favoriteCategoryService;

        public FavoriteCategoriesController(IFavoriteCategoryService favoriteCategoryService)
        {
            _favoriteCategoryService = favoriteCategoryService;
        }

        // Add Category To Favorites
        [HttpPost]
        public async Task<IActionResult> AddToFavorites([FromBody] FavoriteCategoryDtos.AddFavoriteCategoryDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var result = await _favoriteCategoryService.AddToFavoritesAsync(userId!, dto);

            if (!result)
                return BadRequest("Category already exists in favorites or does not exist.");

            return Ok("Category added to favorites successfully.");
        }

        // Get My Favorite Categories
        [HttpGet]
        public async Task<IActionResult> GetMyFavorites()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var favorites = await _favoriteCategoryService.GetUserFavoritesAsync(userId!);

            return Ok(favorites);
        }

        // Remove Category From Favorites
        [HttpDelete("{categoryId}")]
        public async Task<IActionResult> RemoveFromFavorites(int categoryId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var result = await _favoriteCategoryService.RemoveFromFavoritesAsync(userId!, categoryId);

            if (!result)
                return NotFound();

            return NoContent();
        }
    }
}