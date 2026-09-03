using El_3ear.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace El_3ear.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GbifController : ControllerBase
    {
        private readonly GbifService _gbifService;

        public GbifController(GbifService gbifService)
        {
            _gbifService = gbifService;
        }

        [HttpGet("animals")]
        public async Task<IActionResult> GetAnimals()
        {
            var data = await _gbifService.GetAnimalsAsync(5, 0);

            return Ok(data);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("import")]
        public async Task<IActionResult> Import()
        {
            await _gbifService.ImportAllAnimalsAsync();

            return Ok("All animals imported successfully.");
        }
        [HttpGet("media/{gbifKey}")]
        public async Task<IActionResult> GetMedia(int gbifKey)
        {
            var result = await _gbifService.GetAnimalMediaAsync(gbifKey);

            return Content(result, "application/json");
        }
    }
}