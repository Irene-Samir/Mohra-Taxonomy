using System.Text.Json;
using El_3ear.Services.Interfaces;

namespace El_3ear.Services
{
    public class WikimediaService : IWikimediaService
    {
        private readonly HttpClient _httpClient;

        public WikimediaService(HttpClient httpClient)
        {
            _httpClient = httpClient;

            _httpClient.DefaultRequestHeaders.UserAgent.ParseAdd(
                "El3ear/1.0 Educational Animal Project"
            );
        }


        public async Task<List<string>> SearchImagesAsync(
      string scientificName,
      string type)
        {
            var images = new List<string>();

            var searchTerm = $"{scientificName} {type}";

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
                var response = await _httpClient.GetAsync(url);

                if (!response.IsSuccessStatusCode)
                {
                    Console.WriteLine(
                        $"Wikimedia Status: {response.StatusCode}");

                    return images;
                }

                var json = await response.Content.ReadAsStringAsync();

                using var document = JsonDocument.Parse(json);

                if (!document.RootElement.TryGetProperty(
                        "query",
                        out var query))
                {
                    Console.WriteLine("No query found");
                    return images;
                }

                if (!query.TryGetProperty(
                        "pages",
                        out var pages))
                {
                    Console.WriteLine("No pages found");
                    return images;
                }

                foreach (var page in pages.EnumerateObject())
                {
                    var pageData = page.Value;

                    var title = "";

                    if (pageData.TryGetProperty(
                            "title",
                            out var titleProperty))
                    {
                        title = titleProperty.GetString() ?? "";
                    }

                    Console.WriteLine(
                        $"Wikimedia result: {title}");

                    if (!pageData.TryGetProperty(
                            "imageinfo",
                            out var imageInfo))
                        continue;

                    foreach (var info in imageInfo.EnumerateArray())
                    {
                        if (!info.TryGetProperty(
                                "url",
                                out var urlProperty))
                            continue;

                        var imageUrl =
                            urlProperty.GetString();

                        if (string.IsNullOrWhiteSpace(imageUrl))
                            continue;

                        if (!images.Contains(imageUrl))
                        {
                            images.Add(imageUrl);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(
                    $"Wikimedia Error: {ex.Message}");
            }

            return images;
        }


        private List<string> GetSearchTerms(
            string scientificName,
            string type)
        {
            var terms = new List<string>();

            switch (type.ToLower())
            {
                case "skeleton":

                    terms.Add(
                        $"{scientificName} skeleton");

                    break;

                case "anatomy":

                    terms.Add(
                        $"{scientificName} anatomy");

                    terms.Add(
                        $"{scientificName} dissection");

                    break;

                case "muscles":

                    terms.Add(
                        $"{scientificName} muscle");

                    terms.Add(
                        $"{scientificName} musculature");

                    terms.Add(
                        $"{scientificName} myology");

                    break;
            }

            return terms
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Distinct()
                .ToList();
        }


        private bool IsValidImage(
            string title,
            string type)
        {
            var text = title.ToLower();

            switch (type.ToLower())
            {
                case "skeleton":

                    return text.Contains("skeleton");

                case "anatomy":

                    return text.Contains("anatom") ||
                           text.Contains("dissection");

                case "muscles":

                    return text.Contains("muscle") ||
                           text.Contains("musculature") ||
                           text.Contains("myology");

                default:

                    return false;
            }
        }


        private bool IsImageFile(string url)
        {
            var lower = url.ToLower();

            return lower.Contains(".jpg") ||
                   lower.Contains(".jpeg") ||
                   lower.Contains(".png") ||
                   lower.Contains(".webp");
        }
    }
}