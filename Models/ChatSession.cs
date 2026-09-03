namespace El_3ear.Models
{
    public class ChatSession
    {
        public int Id { get; set; }

        public string UserId { get; set; } = null!;

        public string Title { get; set; } = null!;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation Properties
        public virtual ApplicationUser User { get; set; } = null!;

        public virtual ICollection<ChatHistory> Messages { get; set; }
            = new List<ChatHistory>();
    }
}