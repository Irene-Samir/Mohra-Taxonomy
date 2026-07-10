namespace El_3ear.Models
{
    public class FavoriteAnimal
    {
        public int Id { get; set; }

        public string UserId { get; set; } = null!;

        public int AnimalId { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ApplicationUser User { get; set; } = null!;

        public Animal Animal { get; set; } = null!;
    }
}
