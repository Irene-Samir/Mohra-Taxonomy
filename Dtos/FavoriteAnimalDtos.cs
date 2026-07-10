namespace El_3ear.Dtos
{
    public class FavoriteAnimalDtos
    {
        public class AddFavoriteAnimalDto
        {
            public int AnimalId { get; set; }
        }

    
        public class FavoriteAnimalDto
        {
            public int Id { get; set; }

            public int AnimalId { get; set; }

            public string AnimalName { get; set; } = null!;

            public DateTime CreatedAt { get; set; }
        }
    }
}