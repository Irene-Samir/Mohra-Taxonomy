using El_3ear.Dtos;
using El_3ear.Models;
using El_3ear.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using static El_3ear.Dtos.AnimalDtos;
using static El_3ear.Dtos.TaxonomyDtos;

namespace El_3ear.Services
{
    public class TaxonomyService : ITaxonomyService
    {
        private readonly AppDbContext _context;

        public TaxonomyService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<TaxonomyNodeDto>> GetTaxonomyTreeAsync()
        {
            var categories = await _context.Categories
                .AsNoTracking()
                .ToListAsync();

            // التصنيفات الرئيسية (اللي ملهاش Parent)
            var roots = categories
                .Where(c => c.ParentId == null)
                .ToList();

            // الأبناء فقط
            var lookup = categories
                .Where(c => c.ParentId != null)
                .GroupBy(c => c.ParentId!.Value)
                .ToDictionary(g => g.Key, g => g.ToList());

            return BuildTree(lookup, roots);
        }

        private List<TaxonomyNodeDto> BuildTree(
            Dictionary<int, List<Category>> lookup,
            List<Category> categories)
        {
            return categories.Select(category => new TaxonomyNodeDto
            {
                Id = category.Id,
                Name = category.Name,
                Rank = category.Rank,

                Children = lookup.ContainsKey(category.Id)
                    ? BuildTree(lookup, lookup[category.Id])
                    : new List<TaxonomyNodeDto>()
            }).ToList();
        }

        public async Task<List<AnimalTaxonomyDto>> GetAnimalTaxonomyAsync(int animalId)
        {
            var animal = await _context.Animals
                .Include(a => a.Category)
                .FirstOrDefaultAsync(a => a.Id == animalId);

            if (animal == null)
                return new List<AnimalTaxonomyDto>();

            var result = new List<AnimalTaxonomyDto>();
            var current = animal.Category;

            while (current != null)
            {
                result.Add(new AnimalTaxonomyDto
                {
                    Id = current.Id,
                    Name = current.Name,
                    Rank = current.Rank
                });

                current = await _context.Categories
                    .FirstOrDefaultAsync(c => c.Id == current.ParentId);
            }

            result.Reverse();
            return result;
        }

        public async Task<List<GetAnimalDto>?> GetAnimalsByCategoryAsync(int categoryId)
        {
            var categories = await _context.Categories
                .AsNoTracking()
                .ToListAsync();

            var selectedCategory = categories
                .FirstOrDefault(c => c.Id == categoryId);

            if (selectedCategory == null)
                return null;

            // كل الـ Category IDs تحت التصنيف المختار مع التصنيف نفسه
            var categoryIds = new HashSet<int>
            {
                categoryId
            };

            var childrenLookup = categories
                .Where(c => c.ParentId != null)
                .GroupBy(c => c.ParentId!.Value)
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(c => c.Id).ToList()
                );

            var queue = new Queue<int>();
            queue.Enqueue(categoryId);

            while (queue.Count > 0)
            {
                var currentId = queue.Dequeue();

                if (!childrenLookup.TryGetValue(currentId, out var children))
                    continue;

                foreach (var childId in children)
                {
                    if (categoryIds.Add(childId))
                    {
                        queue.Enqueue(childId);
                    }
                }
            }

            // الحيوانات المرتبطة بأي Category داخل الشجرة
            var animals = await _context.Animals
                .Include(a => a.Category)
                .Where(a => categoryIds.Contains(a.CategoryId))
                .AsNoTracking()
                .ToListAsync();

            return animals.Select(a => new GetAnimalDto
            {
                Id = a.Id,
                Name = a.Name,
                ScientificName = a.ScientificName,
                Description = a.Description,
                Habitat = a.Habitat,
                Diet = a.Diet,
                CategoryId = a.CategoryId,
                CategoryName = a.Category != null ? a.Category.Name : null
            }).ToList();
        }
    }
}