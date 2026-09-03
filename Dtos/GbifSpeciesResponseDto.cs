using System.Text.Json.Serialization;

namespace El_3ear.DTOs
{
    public class GbifSpeciesResponseDto
    {
        [JsonPropertyName("results")]
        public List<GbifSpeciesDto> Results { get; set; } = new();
    }

    public class GbifSpeciesDto
    {
        [JsonPropertyName("key")]
        public int Key { get; set; }

        [JsonPropertyName("canonicalName")]
        public string? CanonicalName { get; set; }

        [JsonPropertyName("scientificName")]
        public string? ScientificName { get; set; }

        [JsonPropertyName("kingdom")]
        public string? Kingdom { get; set; }

        [JsonPropertyName("phylum")]
        public string? Phylum { get; set; }

        [JsonPropertyName("class")]
        public string? Class { get; set; }

        [JsonPropertyName("order")]
        public string? Order { get; set; }

        [JsonPropertyName("family")]
        public string? Family { get; set; }

        [JsonPropertyName("genus")]
        public string? Genus { get; set; }
    }
}