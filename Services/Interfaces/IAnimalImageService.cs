using El_3ear.Dtos;

namespace El_3ear.Services.Interfaces
{
    public interface IAnimalImageService
    {
        Task<List<AnimalImageDto>> GetByAnimalIdAsync(int animalId);

        Task<AnimalImageDto> UploadAsync(int animalId, UploadAnimalImageDto dto);

        Task<bool> DeleteAsync(int imageId);
    }
}