using AutoMapper;
using El_3ear.Dtos;
using El_3ear.Models;
using El_3ear.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace El_3ear.Services
{
    public class AnimalService : IAnimalService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public AnimalService(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<List<AnimalDtos.GetAnimalDto>> GetAllAsync(
     int page = 1,
     int pageSize = 24)
        {
            if (page < 1)
                page = 1;

            if (pageSize < 1)
                pageSize = 24;

            if (pageSize > 100)
                pageSize = 100;

            var animals = await _context.Animals
                .Include(a => a.Category)
                .AsNoTracking()
                .OrderBy(a => a.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return _mapper.Map<List<AnimalDtos.GetAnimalDto>>(animals);
        }

        public async Task<AnimalDtos.GetAnimalDto?> GetByIdAsync(int id)
        {
            var animal = await _context.Animals
                .Include(a => a.Category)
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.Id == id);

            if (animal == null)
                return null;

            return _mapper.Map<AnimalDtos.GetAnimalDto>(animal);
        }

        public async Task<AnimalDtos.GetAnimalDto> CreateAsync(AnimalDtos.CreateAnimalDto dto)
        {
            var category = await _context.Categories
                .FirstOrDefaultAsync(c => c.Id == dto.CategoryId);

            if (category == null)
                throw new Exception("Category not found.");

            var animal = _mapper.Map<Animal>(dto);

            _context.Animals.Add(animal);

            await _context.SaveChangesAsync();

            animal.Category = category;

            return _mapper.Map<AnimalDtos.GetAnimalDto>(animal);
        }

        public async Task<AnimalDtos.GetAnimalDto?> UpdateAsync(int id, AnimalDtos.UpdateAnimalDto dto)
        {
            var animal = await _context.Animals
                .Include(a => a.Category)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (animal == null)
                return null;

            var category = await _context.Categories
                .FirstOrDefaultAsync(c => c.Id == dto.CategoryId);

            if (category == null)
                throw new Exception("Category not found.");

            _mapper.Map(dto, animal);

            animal.Category = category;

            await _context.SaveChangesAsync();

            return _mapper.Map<AnimalDtos.GetAnimalDto>(animal);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var animal = await _context.Animals
                .FirstOrDefaultAsync(a => a.Id == id);

            if (animal == null)
                return false;

            _context.Animals.Remove(animal);

            await _context.SaveChangesAsync();

            return true;
        }
        public async Task<int> GetAnimalsCountAsync()
        {
            return await _context.Animals.CountAsync();
        }
        public async Task<List<AnimalDtos.GetAnimalDto>> GetByCategoryAsync(int categoryId)
        {
            // Get all categories
            var categories = await _context.Categories
                .AsNoTracking()
                .ToListAsync();

            // Check if the selected category exists
            var selectedCategory = categories
                .FirstOrDefault(c => c.Id == categoryId);

            if (selectedCategory == null)
                return new List<AnimalDtos.GetAnimalDto>();

            // Build parent -> children lookup
            var childrenLookup = categories
                .Where(c => c.ParentId != null)
                .GroupBy(c => c.ParentId!.Value)
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(c => c.Id).ToList()
                );

            // Collect selected category + all descendants
            var categoryIds = new List<int>();

            void AddDescendants(int currentCategoryId)
            {
                if (categoryIds.Contains(currentCategoryId))
                    return;

                categoryIds.Add(currentCategoryId);

                if (childrenLookup.TryGetValue(currentCategoryId, out var children))
                {
                    foreach (var childId in children)
                    {
                        AddDescendants(childId);
                    }
                }
            }

            AddDescendants(categoryId);

            // Get all animals whose category is
            // the selected category OR any descendant category
            var animals = await _context.Animals
                .Include(a => a.Category)
                .AsNoTracking()
                .Where(a => categoryIds.Contains(a.CategoryId))
                .OrderBy(a => a.Id)
                .ToListAsync();

            return _mapper.Map<List<AnimalDtos.GetAnimalDto>>(animals);
        }
    }
}