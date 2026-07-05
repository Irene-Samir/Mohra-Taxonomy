namespace El_3ear.Dtos
{
    public class CategoryDtos
    {
        public class CreateCategoryDto
        {
            public string Name { get; set; } = null!;

            public string Rank { get; set; } = null!;

            public int? ParentId { get; set; }

            public string? Description { get; set; }

            public IFormFile? Image { get; set; }
        }
        public class UpdateCategoryDto
        {
            public string Name { get; set; } = null!;

            public string Rank { get; set; } = null!;

            public int? ParentId { get; set; }

            public string? Description { get; set; }

            public IFormFile? Image { get; set; }
        }
        public class GetCategoryDto
        {
            public int Id { get; set; }

            public string Name { get; set; } = null!;

            public string Rank { get; set; } = null!;

            public int? ParentId { get; set; }

            public string? Description { get; set; }

            public string? ImageUrl { get; set; }
        }
    }
}
