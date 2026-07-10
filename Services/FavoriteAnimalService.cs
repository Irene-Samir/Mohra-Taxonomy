using AutoMapper;
using AutoMapper.QueryableExtensions;
using El_3ear.Dtos;
using El_3ear.Models;
using El_3ear.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace El_3ear.Services
{
    public class FavoriteAnimalService : IFavoriteAnimalService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public FavoriteAnimalService(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<bool> AddToFavoritesAsync(string userId, FavoriteAnimalDtos.AddFavoriteAnimalDto dto)
        {
            // التأكد أن الحيوان موجود
            var animalExists = await _context.Animals
                .AnyAsync(a => a.Id == dto.AnimalId);

            if (!animalExists)
                return false;

            // التأكد أنه ليس موجودًا بالفعل في المفضلة
            var exists = await _context.FavoriteAnimals
                .AnyAsync(f => f.UserId == userId && f.AnimalId == dto.AnimalId);

            if (exists)
                return false;

            var favorite = new FavoriteAnimal
            {
                UserId = userId,
                AnimalId = dto.AnimalId
            };

            _context.FavoriteAnimals.Add(favorite);

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<List<FavoriteAnimalDtos.FavoriteAnimalDto>> GetUserFavoritesAsync(string userId)
        {
            var favorites = await _context.FavoriteAnimals
                .Include(f => f.Animal)
                .Where(f => f.UserId == userId)
                .ToListAsync();

            return _mapper.Map<List<FavoriteAnimalDtos.FavoriteAnimalDto>>(favorites);
        }

        public async Task<bool> RemoveFromFavoritesAsync(string userId, int animalId)
        {
            var favorite = await _context.FavoriteAnimals
                .FirstOrDefaultAsync(f =>
                    f.UserId == userId &&
                    f.AnimalId == animalId);

            if (favorite == null)
                return false;

            _context.FavoriteAnimals.Remove(favorite);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}