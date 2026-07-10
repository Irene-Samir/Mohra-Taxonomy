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
    public class FavoriteAnimalsController : ControllerBase
    {
        private readonly IFavoriteAnimalService _favoriteAnimalService;

        public FavoriteAnimalsController(IFavoriteAnimalService favoriteAnimalService)
        {
            _favoriteAnimalService = favoriteAnimalService;
        }

        // Add Animal To Favorites
        [HttpPost]
        public async Task<IActionResult> AddToFavorites([FromBody] FavoriteAnimalDtos.AddFavoriteAnimalDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var result = await _favoriteAnimalService.AddToFavoritesAsync(userId!, dto);

            if (!result)
                return BadRequest("Animal already exists in favorites or does not exist.");

            return Ok("Animal added to favorites successfully.");
        }

        // Get My Favorite Animals
        [HttpGet]
        public async Task<IActionResult> GetMyFavorites()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var favorites = await _favoriteAnimalService.GetUserFavoritesAsync(userId!);

            return Ok(favorites);
        }

        // Remove Animal From Favorites
        [HttpDelete("{animalId}")]
        public async Task<IActionResult> RemoveFromFavorites(int animalId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var result = await _favoriteAnimalService.RemoveFromFavoritesAsync(userId!, animalId);

            if (!result)
                return NotFound();

            return NoContent();
        }
    }
}