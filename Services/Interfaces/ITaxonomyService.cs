using static El_3ear.Dtos.AnimalDtos;
using static El_3ear.Dtos.TaxonomyDtos;

namespace El_3ear.Services.Interfaces
{
    public interface ITaxonomyService
    {
        Task<List<TaxonomyNodeDto>> GetTaxonomyTreeAsync();

        Task<List<AnimalTaxonomyDto>> GetAnimalTaxonomyAsync(int animalId);

        Task<List<GetAnimalDto>?> GetAnimalsByCategoryAsync(int categoryId);
    }
}