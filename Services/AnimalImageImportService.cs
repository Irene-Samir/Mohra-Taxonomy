using System.Text.Json;
using El_3ear.Models;
using El_3ear.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace El_3ear.Services
{
    public class AnimalImageImportService : IAnimalImageImportService
    {
        private readonly AppDbContext _context;
        private readonly HttpClient _httpClient;

        public AnimalImageImportService(
            AppDbContext context,
            HttpClient httpClient)
        {
            _context = context;
            _httpClient = httpClient;

            _httpClient.DefaultRequestHeaders.UserAgent.ParseAdd(
                "El3ear/1.0 Educational Animal Project"
            );
        }


        // =====================================================
        // GBIF
        // الصور الخارجية External
        // =====================================================

        public async Task ImportGbifImagesAsync()
        {
            var animals = await _context.Animals
                .ToListAsync();

            foreach (var animal in animals)
            {
                try
                {
                    var url =
                        $"https://api.gbif.org/v1/occurrence/search" +
                        $"?taxon_key={animal.GbifKey}" +
                        $"&media_type=StillImage" +
                        $"&limit=10";

                    var response =
                        await _httpClient.GetAsync(url);

                    if (!response.IsSuccessStatusCode)
                        continue;

                    var json =
                        await response.Content.ReadAsStringAsync();

                    using var document =
                        JsonDocument.Parse(json);

                    var results =
                        document.RootElement
                            .GetProperty("results");

                    foreach (var result in results.EnumerateArray())
                    {
                        if (!result.TryGetProperty(
                                "media",
                                out var media))
                            continue;

                        foreach (var img in media.EnumerateArray())
                        {
                            if (!img.TryGetProperty(
                                    "identifier",
                                    out var identifier))
                                continue;

                            var imageUrl =
                                identifier.GetString();

                            if (string.IsNullOrWhiteSpace(imageUrl))
                                continue;

                            var exists =
                                await _context.AnimalImages
                                    .AnyAsync(x =>
                                        x.AnimalId == animal.Id &&
                                        x.ImageUrl == imageUrl);

                            if (exists)
                                continue;

                            var animalImage =
                                new AnimalImage
                                {
                                    AnimalId = animal.Id,

                                    ImageUrl = imageUrl,

                                    Description =
                                        "External image from GBIF",

                                    Type = "External"
                                };

                            _context.AnimalImages.Add(
                                animalImage);
                        }
                    }

                    await _context.SaveChangesAsync();

                    Console.WriteLine(
                        $"GBIF images imported for {animal.Name}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine(
                        $"GBIF Error {animal.Name}: {ex.Message}");
                }
            }
        }


        // =====================================================
        // Wikimedia
        // Skeleton / Anatomy / Muscles
        // =====================================================

        public async Task ImportImagesForAnimalAsync(int animalId)
        {
            var animal = await _context.Animals
                .FirstOrDefaultAsync(a => a.Id == animalId);

            if (animal == null)
            {
                Console.WriteLine($"Animal {animalId} not found.");
                return;
            }

            if (string.IsNullOrWhiteSpace(animal.ScientificName))
            {
                Console.WriteLine(
                    $"Animal {animal.Name} has no scientific name.");

                return;
            }

            Console.WriteLine(
                $"Searching Wikimedia for: {animal.ScientificName}");

            int totalAdded = 0;

            var types = new[]
            {
        "Skeleton",
        "Anatomy",
        "Muscles"
    };

            foreach (var type in types)
            {
                Console.WriteLine(
                    $"Searching {type}...");

                var images = await SearchWikimediaImagesAsync(
                   animal.ScientificName,
                   animal.Name,
                   type);

                Console.WriteLine(
                    $"Found {images.Count} images for {type}");

                foreach (var imageUrl in images)
                {
                    var exists = await _context.AnimalImages
                        .AnyAsync(x =>
                            x.AnimalId == animal.Id &&
                            x.ImageUrl == imageUrl);

                    if (exists)
                        continue;

                    var animalImage = new AnimalImage
                    {
                        AnimalId = animal.Id,
                        ImageUrl = imageUrl,
                        Type = type,
                        Description =
                            $"Wikimedia {type} image"
                    };

                    _context.AnimalImages.Add(animalImage);

                    totalAdded++;
                }
            }

            await _context.SaveChangesAsync();

            Console.WriteLine(
                $"TOTAL IMAGES ADDED: {totalAdded}");
        }


        // =====================================================
        // كل الحيوانات
        // =====================================================

        public async Task ImportImagesForAllAnimalsAsync()
        {
            var animals =
                await _context.Animals
                    .ToListAsync();

            foreach (var animal in animals)
            {
                try
                {
                    await ImportImagesForAnimalAsync(
                        animal.Id);
                }
                catch (Exception ex)
                {
                    Console.WriteLine(
                        $"Error importing {animal.Name}: {ex.Message}");
                }
            }
        }


        // =====================================================
        // Wikimedia API
        // =====================================================

        private async Task<List<string>>
            SearchWikimediaImagesAsync(
                string scientificName,
                string animalName,
                string type)
        {
            var images =
                new List<string>();


            var searchTerms =
                GetSearchTerms(
                    scientificName,
                    animalName,
                    type);


            foreach (var searchTerm in searchTerms)
            {
                var url =
                    "https://commons.wikimedia.org/w/api.php" +
                    "?action=query" +
                    "&format=json" +
                    "&generator=search" +
                    $"&gsrsearch={Uri.EscapeDataString(searchTerm)}" +
                    "&gsrnamespace=6" +
                    "&gsrlimit=20" +
                    "&prop=imageinfo" +
                    "&iiprop=url";


                try
                {
                    var response =
                        await _httpClient.GetAsync(url);

                    if (!response.IsSuccessStatusCode)
                        continue;


                    var json =
                        await response.Content
                            .ReadAsStringAsync();


                    using var document =
                        JsonDocument.Parse(json);


                    if (!document.RootElement.TryGetProperty(
                            "query",
                            out var query))
                        continue;


                    if (!query.TryGetProperty(
                            "pages",
                            out var pages))
                        continue;


                    foreach (var page in pages.EnumerateObject())
                    {
                        var pageData =
                            page.Value;


                        var title = "";

                        if (pageData.TryGetProperty(
                                "title",
                                out var titleProperty))
                        {
                            title =
                                titleProperty
                                    .GetString() ?? "";
                        }


                        // نتأكد إن الصورة فعلًا مناسبة للنوع
                        //if (!IsValidImage(title, type))
                        //    continue;


                        if (!pageData.TryGetProperty(
                                "imageinfo",
                                out var imageInfo))
                            continue;


                        foreach (var info in
                                 imageInfo.EnumerateArray())
                        {
                            if (!info.TryGetProperty(
                                    "url",
                                    out var urlProperty))
                                continue;


                            var imageUrl =
                                urlProperty.GetString();


                            if (string.IsNullOrWhiteSpace(
                                    imageUrl))
                                continue;


                            //if (!IsImageFile(imageUrl))
                            //    continue;


                            if (!images.Contains(
                                    imageUrl))
                            {
                                images.Add(imageUrl);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(
                        $"Wikimedia error: {ex.Message}");
                }
            }


            return images;
        }


        // =====================================================
        // Search Words
        // =====================================================

        private List<string> GetSearchTerms(
            string scientificName,
            string animalName,
            string type)
        {
            var terms =
                new List<string>();


            switch (type.ToLower())
            {
                case "skeleton":

                    terms.Add(
                        $"{scientificName} skeleton");

                    terms.Add(
                        $"{animalName} skeleton");

                    break;


                case "anatomy":

                    terms.Add(
                        $"{scientificName} anatomy");

                    terms.Add(
                        $"{animalName} anatomy");

                    terms.Add(
                        $"{animalName} dissection");

                    break;


                case "muscles":

                    terms.Add(
                        $"{scientificName} muscle");

                    terms.Add(
                        $"{scientificName} musculature");

                    terms.Add(
                        $"{animalName} muscle anatomy");

                    terms.Add(
                        $"{animalName} musculature");

                    break;
            }


            return terms
                .Where(x =>
                    !string.IsNullOrWhiteSpace(x))
                .Distinct()
                .ToList();
        }


        // =====================================================
        // التأكد إن الصورة من النوع المطلوب
        // =====================================================

        private bool IsValidImage(
            string title,
            string type)
        {
            var text =
                title.ToLower();


            switch (type.ToLower())
            {
                case "skeleton":

                    return text.Contains(
                        "skeleton");


                case "anatomy":

                    return text.Contains("anatom") ||
                           text.Contains("dissection");


                case "muscles":

                    return text.Contains("muscle") ||
                           text.Contains("musculature") ||
                           text.Contains("myology") ||
                           text.Contains("anatom");


                default:

                    return false;
            }
        }


        // =====================================================
        // أنواع الصور المسموحة
        // =====================================================

        private bool IsImageFile(string url)
        {
            if (string.IsNullOrWhiteSpace(url))
                return false;

            var lower = url.ToLower();

            return lower.Contains(".jpg") ||
                   lower.Contains(".jpeg") ||
                   lower.Contains(".png") ||
                   lower.Contains(".webp");
        }
    }
}