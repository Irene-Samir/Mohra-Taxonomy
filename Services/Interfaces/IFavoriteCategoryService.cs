using El_3ear.Dtos;

namespace El_3ear.Services.Interfaces
{
    public interface IFavoriteCategoryService
    {
        Task<bool> AddToFavoritesAsync(string userId, FavoriteCategoryDtos.AddFavoriteCategoryDto dto);

        Task<bool> RemoveFromFavoritesAsync(string userId, int categoryId);

        Task<List<FavoriteCategoryDtos.FavoriteCategoryDto>> GetUserFavoritesAsync(string userId);
    }
}