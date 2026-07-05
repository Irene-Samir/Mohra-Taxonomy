using AutoMapper;
using El_3ear.Dtos;
using El_3ear.Models;
using El_3ear.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace El_3ear.Services
{
    public class AnimalImageService : IAnimalImageService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;
        private readonly IFileService _fileService;

        public AnimalImageService(
            AppDbContext context,
            IMapper mapper,
            IFileService fileService)
        {
            _context = context;
            _mapper = mapper;
            _fileService = fileService;
        }

        public async Task<List<AnimalImageDto>> GetByAnimalIdAsync(int animalId)
        {
            var images = await _context.AnimalImages
                .Where(x => x.AnimalId == animalId)
                .AsNoTracking()
                .ToListAsync();

            return _mapper.Map<List<AnimalImageDto>>(images);
        }

        public async Task<AnimalImageDto> UploadAsync(int animalId, UploadAnimalImageDto dto)
        {
            var animal = await _context.Animals
                .FirstOrDefaultAsync(x => x.Id == animalId);

            if (animal == null)
                throw new Exception("Animal not found.");

            var imagePath = await _fileService.UploadImageAsync(
                dto.Image,
                "uploads/animals");

            var animalImage = new AnimalImage
            {
                AnimalId = animalId,
                ImageUrl = imagePath,
                Description = dto.Description
            };

            _context.AnimalImages.Add(animalImage);

            await _context.SaveChangesAsync();

            return _mapper.Map<AnimalImageDto>(animalImage);
        }

        public async Task<bool> DeleteAsync(int imageId)
        {
            var image = await _context.AnimalImages
                .FirstOrDefaultAsync(x => x.Id == imageId);

            if (image == null)
                return false;

            _fileService.DeleteImage(image.ImageUrl);

            _context.AnimalImages.Remove(image);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}