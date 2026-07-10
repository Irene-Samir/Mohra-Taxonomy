using El_3ear.Dtos;
using El_3ear.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace El_3ear.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AnimalImageController : ControllerBase
    {
        private readonly IAnimalImageService _animalImageService;

        public AnimalImageController(IAnimalImageService animalImageService)
        {
            _animalImageService = animalImageService;
        }

        // Upload Image
        [Authorize(Roles = "Admin")]
        [HttpPost("{animalId}")]
        public async Task<IActionResult> UploadImage(
            int animalId,
            [FromForm] UploadAnimalImageDto dto)
        {
            var result = await _animalImageService.UploadAsync(animalId, dto);

            if (result == null)
                return NotFound("Animal not found.");

            return Ok(result);
        }

        // Get Images By Animal
        [HttpGet("{animalId}")]
        public async Task<IActionResult> GetImagesByAnimal(int animalId)
        {
            var images = await _animalImageService.GetByAnimalIdAsync(animalId);

            return Ok(images);
        }

        // Delete Image
        [Authorize(Roles = "Admin")]
        [HttpDelete("{imageId}")]
        public async Task<IActionResult> DeleteImage(int imageId)
        {
            var result = await _animalImageService.DeleteAsync(imageId);

            if (!result)
                return NotFound("Image not found.");

            return NoContent();
        }
    }
}