using System.Text.Json;
using El_3ear.DTOs;
using El_3ear.Models;
using El_3ear.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace El_3ear.Services
{
    public class GbifService
    {


        private readonly HttpClient _httpClient;
        private readonly ICategoryService _categoryService;
        private readonly AppDbContext _context;

        public GbifService(
            HttpClient httpClient,
            ICategoryService categoryService,
            AppDbContext context)
        {
            _httpClient = httpClient;
            _categoryService = categoryService;
            _context = context;
        }
        public async Task<GbifSpeciesResponseDto?> GetAnimalsAsync(int highertaxonKey, int limit = 100, int offset = 0)
        {
            var url = $"https://api.gbif.org/v1/species/search?highertaxon_key={highertaxonKey}&rank=SPECIES&limit={limit}&offset={offset}";

            var response = await _httpClient.GetAsync(url);

            if (!response.IsSuccessStatusCode)
                return null;

            var json = await response.Content.ReadAsStringAsync();

            return JsonSerializer.Deserialize<GbifSpeciesResponseDto>(
                json,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
        }

        public async Task ImportAnimalsAsync()
        {
            int limit = 100;
            int offset = 0;

            while (true)
            {
                var data = await GetAnimalsAsync(limit, offset);

                if (data == null || !data.Results.Any())
                    break;

                foreach (var item in data.Results)
                {
                    var kingdom = await _categoryService.GetOrCreateCategoryAsync(
                        item.Kingdom!,
                        "KINGDOM",
                        null);

                    var phylum = await _categoryService.GetOrCreateCategoryAsync(
                        item.Phylum!,
                        "PHYLUM",
                        kingdom.Id);

                    Category? classCategory = null;

                    if (!string.IsNullOrWhiteSpace(item.Class))
                    {
                        classCategory = await _categoryService.GetOrCreateCategoryAsync(
                            item.Class,
                            "CLASS",
                            phylum.Id);
                    }

                    Category? orderCategory = null;

                    if (!string.IsNullOrWhiteSpace(item.Order))
                    {
                        orderCategory = await _categoryService.GetOrCreateCategoryAsync(
                            item.Order,
                            "ORDER",
                            classCategory?.Id ?? phylum.Id);
                    }

                    Category? familyCategory = null;

                    if (!string.IsNullOrWhiteSpace(item.Family))
                    {
                        familyCategory = await _categoryService.GetOrCreateCategoryAsync(
                            item.Family,
                            "FAMILY",
                            orderCategory?.Id ?? classCategory?.Id ?? phylum.Id);
                    }

                    Category? genusCategory = null;

                    if (!string.IsNullOrWhiteSpace(item.Genus))
                    {
                        genusCategory = await _categoryService.GetOrCreateCategoryAsync(
                            item.Genus,
                            "GENUS",
                            familyCategory?.Id ?? orderCategory?.Id ?? classCategory?.Id ?? phylum.Id);
                    }

                    var existingAnimal = await _context.Animals
                        .FirstOrDefaultAsync(a => a.ScientificName == item.ScientificName);

                    if (existingAnimal != null)
                        continue;

                    var animal = new Animal
                    {
                        GbifKey = item.Key,
                        Name = item.CanonicalName ?? item.ScientificName ?? "Unknown",
                        ScientificName = item.ScientificName,
                        CategoryId = genusCategory?.Id
                                     ?? familyCategory?.Id
                                     ?? orderCategory?.Id
                                     ?? classCategory?.Id
                                     ?? phylum.Id,
                        Description = null,
                        Habitat = null,
                        Diet = null
                    };

                    _context.Animals.Add(animal);
                }

                await _context.SaveChangesAsync();

                offset += limit;

                Console.WriteLine($"Imported {offset} animals...");
            }
        }
        public async Task ImportAnimalsByPhylumAsync(int highertaxonKey)
        {
            int limit = 100;
            int offset = 0;

            while (true)
            {
                var data = await GetAnimalsAsync(highertaxonKey, limit, offset);

                if (data == null || !data.Results.Any())
                    break;

                foreach (var item in data.Results)
                {
                    var kingdom = await _categoryService.GetOrCreateCategoryAsync(
                        item.Kingdom!,
                        "KINGDOM",
                        null);

                    var phylum = await _categoryService.GetOrCreateCategoryAsync(
                        item.Phylum!,
                        "PHYLUM",
                        kingdom.Id);

                    Category? classCategory = null;

                    if (!string.IsNullOrWhiteSpace(item.Class))
                    {
                        classCategory = await _categoryService.GetOrCreateCategoryAsync(
                            item.Class,
                            "CLASS",
                            phylum.Id);
                    }

                    Category? orderCategory = null;

                    if (!string.IsNullOrWhiteSpace(item.Order))
                    {
                        orderCategory = await _categoryService.GetOrCreateCategoryAsync(
                            item.Order,
                            "ORDER",
                            classCategory?.Id ?? phylum.Id);
                    }

                    Category? familyCategory = null;

                    if (!string.IsNullOrWhiteSpace(item.Family))
                    {
                        familyCategory = await _categoryService.GetOrCreateCategoryAsync(
                            item.Family,
                            "FAMILY",
                            orderCategory?.Id ?? classCategory?.Id ?? phylum.Id);
                    }

                    Category? genusCategory = null;

                    if (!string.IsNullOrWhiteSpace(item.Genus))
                    {
                        genusCategory = await _categoryService.GetOrCreateCategoryAsync(
                            item.Genus,
                            "GENUS",
                            familyCategory?.Id ?? orderCategory?.Id ?? classCategory?.Id ?? phylum.Id);
                    }

                    var existingAnimal = await _context.Animals
                        .FirstOrDefaultAsync(a => a.ScientificName == item.ScientificName);

                    if (existingAnimal != null)
                        continue;

                    var animal = new Animal
                    {
                        GbifKey = item.Key,
                        Name = item.CanonicalName ?? item.ScientificName ?? "Unknown",
                        ScientificName = item.ScientificName,
                        CategoryId = genusCategory?.Id
                                     ?? familyCategory?.Id
                                     ?? orderCategory?.Id
                                     ?? classCategory?.Id
                                     ?? phylum.Id,
                        Description = null,
                        Habitat = null,
                        Diet = null
                    };

                    _context.Animals.Add(animal);
                }
                await _context.SaveChangesAsync();

                offset += limit;

                Console.WriteLine($"Imported {offset} animals...");
            }

        }
        public async Task ImportAllAnimalsAsync()
        {
            // Chordata
            await ImportAnimalsByPhylumAsync(44);

            // Arthropoda
            await ImportAnimalsByPhylumAsync(54);

            // Mollusca
            await ImportAnimalsByPhylumAsync(52);

            // Annelida
            await ImportAnimalsByPhylumAsync(42);

            // Cnidaria
            await ImportAnimalsByPhylumAsync(43);

            // Echinodermata
            await ImportAnimalsByPhylumAsync(13);

            // Platyhelminthes
            await ImportAnimalsByPhylumAsync(9);
        }

        public async Task<string> GetAnimalMediaAsync(int gbifKey)
        {
            var response = await _httpClient.GetAsync(
                $"https://api.gbif.org/v1/species/{gbifKey}/media");

            return await response.Content.ReadAsStringAsync();
        }
    }
}