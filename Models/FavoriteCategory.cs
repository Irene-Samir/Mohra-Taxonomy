namespace El_3ear.Models
{
    public class FavoriteCategory
    {
        public int Id { get; set; }

        public string UserId { get; set; } = null!;

        public int CategoryId { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ApplicationUser User { get; set; } = null!;

        public Category Category { get; set; } = null!;
    }
}
