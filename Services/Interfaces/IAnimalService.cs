using El_3ear.Dtos;

namespace El_3ear.Services.Interfaces
{
    public interface IAnimalService
    {
        Task<List<AnimalDtos.GetAnimalDto>> GetAllAsync();

        Task<AnimalDtos.GetAnimalDto?> GetByIdAsync(int id);

        Task<AnimalDtos.GetAnimalDto> CreateAsync(AnimalDtos.CreateAnimalDto dto);

        Task<AnimalDtos.GetAnimalDto?> UpdateAsync(int id, AnimalDtos.UpdateAnimalDto dto);

        Task<bool> DeleteAsync(int id);
    }
}