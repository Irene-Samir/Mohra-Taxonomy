using Microsoft.AspNetCore.Identity;

namespace El_3ear.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string? FullName { get; set; }
        public string? University { get; set; }

        public string? Faculty { get; set; }

        public virtual ICollection<FavoriteAnimal> FavoriteAnimals { get; set; } = new List<FavoriteAnimal>();

        public virtual ICollection<FavoriteCategory> FavoriteCategories { get; set; } = new List<FavoriteCategory>();


        public virtual ICollection<ChatSession> ChatSessions { get; set; } = new List<ChatSession>();

    }
}