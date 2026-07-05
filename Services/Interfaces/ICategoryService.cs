using El_3ear.Dtos;

namespace El_3ear.Services.Interfaces
{
    public interface ICategoryService
    {
        Task<List<CategoryDtos.GetCategoryDto>> GetAllAsync();

        Task<CategoryDtos.GetCategoryDto?> GetByIdAsync(int id);

        Task<CategoryDtos.GetCategoryDto> CreateAsync(CategoryDtos.CreateCategoryDto dto);

        Task<CategoryDtos.GetCategoryDto?> UpdateAsync(int id, CategoryDtos.UpdateCategoryDto dto);

        Task<bool> DeleteAsync(int id);
    }
}