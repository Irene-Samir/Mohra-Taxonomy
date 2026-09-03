using El_3ear.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace El_3ear.Controllers
{
    [ApiController]
    [Route("api/images")]
    [Authorize(Roles = "Admin")]
    public class AnimalImagesImportController : ControllerBase
    {
        private readonly IAnimalImageImportService _service;

        public AnimalImagesImportController(
            IAnimalImageImportService service)
        {
            _service = service;
        }


        // ==========================================
        // GBIF External Images
        // ==========================================

        [HttpPost("import-gbif")]
        public async Task<IActionResult> ImportGbif()
        {
            await _service.ImportGbifImagesAsync();

            return Ok(
                "GBIF external images imported successfully."
            );
        }


        // ==========================================
        // Wikimedia - حيوان واحد
        // ==========================================

        [HttpPost("import/{animalId}")]
        public async Task<IActionResult> ImportAnimal(
            int animalId)
        {
            await _service
                .ImportImagesForAnimalAsync(animalId);

            return Ok(
                "Wikimedia images imported successfully."
            );
        }


        // ==========================================
        // Wikimedia - كل الحيوانات
        // ==========================================

        [HttpPost("import-all")]
        public async Task<IActionResult> ImportAll()
        {
            await _service
                .ImportImagesForAllAnimalsAsync();

            return Ok(
                "Wikimedia images imported for all animals."
            );
        }
    }
}