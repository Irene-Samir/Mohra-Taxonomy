using AutoMapper;
using El_3ear.Dtos;
using El_3ear.Models;
using El_3ear.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace El_3ear.Services
{
    public class FavoriteCategoryService : IFavoriteCategoryService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public FavoriteCategoryService(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<bool> AddToFavoritesAsync(string userId, FavoriteCategoryDtos.AddFavoriteCategoryDto dto)
        {
            var categoryExists = await _context.Categories
                .AnyAsync(c => c.Id == dto.CategoryId);

            if (!categoryExists)
                return false;

            var exists = await _context.FavoriteCategories
                .AnyAsync(f => f.UserId == userId && f.CategoryId == dto.CategoryId);

            if (exists)
                return false;

            var favorite = new FavoriteCategory
            {
                UserId = userId,
                CategoryId = dto.CategoryId
            };

            _context.FavoriteCategories.Add(favorite);

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<List<FavoriteCategoryDtos.FavoriteCategoryDto>> GetUserFavoritesAsync(string userId)
        {
            var favorites = await _context.FavoriteCategories
                .Include(f => f.Category)
                .Where(f => f.UserId == userId)
                .ToListAsync();

            return _mapper.Map<List<FavoriteCategoryDtos.FavoriteCategoryDto>>(favorites);
        }

        public async Task<bool> RemoveFromFavoritesAsync(string userId, int categoryId)
        {
            var favorite = await _context.FavoriteCategories
                .FirstOrDefaultAsync(f =>
                    f.UserId == userId &&
                    f.CategoryId == categoryId);

            if (favorite == null)
                return false;

            _context.FavoriteCategories.Remove(favorite);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}