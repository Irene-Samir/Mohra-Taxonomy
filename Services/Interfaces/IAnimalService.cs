using El_3ear.Dtos;

namespace El_3ear.Services.Interfaces
{
    public interface IAnimalService
    {
        Task<List<AnimalDtos.GetAnimalDto>> GetAllAsync(int page = 1, int pageSize = 24);

        Task<AnimalDtos.GetAnimalDto?> GetByIdAsync(int id);

        Task<AnimalDtos.GetAnimalDto> CreateAsync(AnimalDtos.CreateAnimalDto dto);

        Task<AnimalDtos.GetAnimalDto?> UpdateAsync(int id, AnimalDtos.UpdateAnimalDto dto);

        Task<bool> DeleteAsync(int id);
        Task<int> GetAnimalsCountAsync();
        Task<List<AnimalDtos.GetAnimalDto>> GetByCategoryAsync(int categoryId);
    }
}