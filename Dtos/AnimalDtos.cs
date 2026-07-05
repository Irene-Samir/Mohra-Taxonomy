namespace El_3ear.Dtos
{
    public class AnimalDtos
    {
        public class CreateAnimalDto
        {
            public string Name { get; set; } = null!;

            public string? ScientificName { get; set; }

            public string? Description { get; set; }

            public string? Habitat { get; set; }

            public string? Diet { get; set; }

            public int CategoryId { get; set; }
        }
        public class UpdateAnimalDto
        {
            public string Name { get; set; } = null!;

            public string? ScientificName { get; set; }

            public string? Description { get; set; }

            public string? Habitat { get; set; }

            public string? Diet { get; set; }

            public int CategoryId { get; set; }
        }
        public class GetAnimalDto
        {
            public int Id { get; set; }

            public string Name { get; set; } = null!;

            public string? ScientificName { get; set; }

            public string? Description { get; set; }

            public string? Habitat { get; set; }

            public string? Diet { get; set; }

            public int CategoryId { get; set; }

            public string? CategoryName { get; set; }
        }
    }
}
