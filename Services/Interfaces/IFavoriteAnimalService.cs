using El_3ear.Dtos;

namespace El_3ear.Services.Interfaces
{
    public interface IFavoriteAnimalService
    {
        Task<bool> AddToFavoritesAsync(string userId, FavoriteAnimalDtos.AddFavoriteAnimalDto dto);

        Task<bool> RemoveFromFavoritesAsync(string userId, int animalId);

        Task<List<FavoriteAnimalDtos.FavoriteAnimalDto>> GetUserFavoritesAsync(string userId);
    }
}