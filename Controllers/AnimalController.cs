using El_3ear.Dtos;
using El_3ear.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace El_3ear.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AnimalController : ControllerBase
    {
        private readonly IAnimalService _animalService;

        public AnimalController(IAnimalService animalService)
        {
            _animalService = animalService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(
     [FromQuery] int page = 1,
     [FromQuery] int pageSize = 24)
        {
            var animals = await _animalService.GetAllAsync(page, pageSize);

            return Ok(animals);
        }

        // Get Animal By Id
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var animal = await _animalService.GetByIdAsync(id);

            if (animal == null)
                return NotFound();

            return Ok(animal);
        }

        //// Search Animals
        //[HttpGet("search")]
        //public async Task<IActionResult> Search([FromQuery] string name)
        //{
        //    var animals = await _animalService.SearchAsync(name);

        //    return Ok(animals);
        //}

        // Create Animal
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] AnimalDtos.CreateAnimalDto dto)
        {
            var animal = await _animalService.CreateAsync(dto);

            return Ok(animal);
        }

        // Update Animal
        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] AnimalDtos.UpdateAnimalDto dto)
        {
            var animal = await _animalService.UpdateAsync(id, dto);

            if (animal == null)
                return NotFound();

            return Ok(animal);
        }

        // Delete Animal
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _animalService.DeleteAsync(id);

            if (!result)
                return NotFound();

            return NoContent();
        }
        [HttpGet("count")]
        public async Task<IActionResult> GetAnimalsCount()
        {
            var count = await _animalService.GetAnimalsCountAsync();
            return Ok(count);
        }
        [HttpGet("category/{categoryId}")]
        public async Task<IActionResult> GetByCategory(int categoryId)
        {
            var animals = await _animalService.GetByCategoryAsync(categoryId);

            return Ok(animals);
        }
    }
}