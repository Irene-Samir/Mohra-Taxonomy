using AutoMapper;
using El_3ear.Dtos;
using El_3ear.Models;
using El_3ear.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace El_3ear.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;
        private readonly IFileService _fileService;

        public CategoryService(AppDbContext context, IMapper mapper, IFileService fileService)
        {
            _context = context;
            _mapper = mapper;
            _fileService = fileService;
        }

        public async Task<List<CategoryDtos.GetCategoryDto>> GetAllAsync()
        {
            var categories = await _context.Categories
                .AsNoTracking()
                .ToListAsync();

            return _mapper.Map<List<CategoryDtos.GetCategoryDto>>(categories);
        }

        public async Task<CategoryDtos.GetCategoryDto?> GetByIdAsync(int id)
        {
            var category = await _context.Categories
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == id);

            if (category == null)
                return null;

            return _mapper.Map<CategoryDtos.GetCategoryDto>(category);
        }

        public async Task<CategoryDtos.GetCategoryDto> CreateAsync(CategoryDtos.CreateCategoryDto dto)
        {
            var category = _mapper.Map<Category>(dto);

            // هنضيف رفع الصورة بعدين
            if (dto.Image != null)
            {
                category.ImageUrl = await _fileService.UploadImageAsync(dto.Image, "uploads/categories");
            }

            _context.Categories.Add(category);

            await _context.SaveChangesAsync();

            return _mapper.Map<CategoryDtos.GetCategoryDto>(category);
        }

        public async Task<CategoryDtos.GetCategoryDto?> UpdateAsync(int id, CategoryDtos.UpdateCategoryDto dto)
        {
            var category = await _context.Categories
                .FirstOrDefaultAsync(c => c.Id == id);

            if (category == null)
                return null;

            _mapper.Map(dto, category);

            // هنضيف تحديث الصورة بعدين
            if (dto.Image != null)
            {
                category.ImageUrl = await _fileService.UploadImageAsync(dto.Image, "uploads/categories");
            }

            await _context.SaveChangesAsync();

            return _mapper.Map<CategoryDtos.GetCategoryDto>(category);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var category = await _context.Categories
                .Include(c => c.InverseParent)
                .Include(c => c.Animals)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (category == null)
                return false;

            // ممنوع حذف تصنيف يحتوي على تصنيفات فرعية
            if (category.InverseParent.Any())
                throw new Exception("This category contains subcategories.");

            // ممنوع حذف تصنيف يحتوي على حيوانات
            if (category.Animals.Any())
                throw new Exception("This category contains animals.");

            _context.Categories.Remove(category);

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<Category> GetOrCreateCategoryAsync(
    string name,
    string rank,
    int? parentId)
        {
            var category = await _context.Categories
                .FirstOrDefaultAsync(c =>
                    c.Name == name &&
                    c.Rank == rank);

            if (category != null)
                return category;

            category = new Category
            {
                Name = name,
                Rank = rank,
                ParentId = parentId,
                ImageUrl = "",
                Description = null
            };

            _context.Categories.Add(category);

            await _context.SaveChangesAsync();

            return category;
        }


    }
}