using El_3ear.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace El_3ear.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TaxonomyController : ControllerBase
    {
        private readonly ITaxonomyService _taxonomyService;

        public TaxonomyController(ITaxonomyService taxonomyService)
        {
            _taxonomyService = taxonomyService;
        }

        // الشجرة كاملة
        [HttpGet("tree")]
        public async Task<IActionResult> GetTree()
        {
            var tree = await _taxonomyService.GetTaxonomyTreeAsync();

            return Ok(tree);
        }

        // تصنيف حيوان معين
        [HttpGet("animal/{animalId}")]
        public async Task<IActionResult> GetAnimalTaxonomy(int animalId)
        {
            var taxonomy = await _taxonomyService.GetAnimalTaxonomyAsync(animalId);

            if (!taxonomy.Any())
                return NotFound();

            return Ok(taxonomy);
        }

        // جميع الحيوانات التابعة لتصنيف ولجميع التصنيفات الفرعية تحته
        [HttpGet("{categoryId}/animals")]
        public async Task<IActionResult> GetAnimalsByCategory(int categoryId)
        {
            var animals = await _taxonomyService
                .GetAnimalsByCategoryAsync(categoryId);

            if (animals == null)
                return NotFound(new { message = $"Category with ID {categoryId} not found." });

            return Ok(animals);
        }
    }
}