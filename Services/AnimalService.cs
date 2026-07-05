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

        public async Task<List<AnimalDtos.GetAnimalDto>> GetAllAsync()
        {
            var animals = await _context.Animals
                .Include(a => a.Category)
                .AsNoTracking()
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
    }
}