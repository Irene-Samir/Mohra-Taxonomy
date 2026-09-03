using El_3ear.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace El_3ear.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WikimediaController : ControllerBase
    {
        private readonly IWikimediaService _wikimediaService;

        public WikimediaController(IWikimediaService wikimediaService)
        {
            _wikimediaService = wikimediaService;
        }

        [HttpGet("search")]
        public async Task<IActionResult> Search(
     string scientificName,
     string type)
        {
            var images = await _wikimediaService
                .SearchImagesAsync(scientificName, type);

            return Ok(images);
        }
    }
}