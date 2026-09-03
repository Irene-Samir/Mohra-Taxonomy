namespace El_3ear.Dtos
{
    public class TaxonomyDtos
    {
        public class TaxonomyNodeDto
        {
            public int Id { get; set; }

            public string Name { get; set; } = null!;

            public string Rank { get; set; } = null!;

            public List<TaxonomyNodeDto> Children { get; set; } = new();
        }

        public class AnimalTaxonomyDto
        {
            public int Id { get; set; }

            public string Name { get; set; } = null!;

            public string Rank { get; set; } = null!;
        }

        public class CategoryAnimalDto
        {
            public int Id { get; set; }
            public string Name { get; set; } = string.Empty;
            public string ScientificName { get; set; } = string.Empty;
            public string? Description { get; set; }
            public string? Habitat { get; set; }
            public string? Diet { get; set; }
            public int CategoryId { get; set; }
            public string CategoryName { get; set; } = string.Empty;
        }

    }
}