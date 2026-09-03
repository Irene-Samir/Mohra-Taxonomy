namespace El_3ear.Models
{
    public class ChatHistory
    {
        public int Id { get; set; }

        public int ChatSessionId { get; set; }

        

        public string Question { get; set; } = null!;

        public string Answer { get; set; } = null!;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        public virtual ChatSession ChatSession { get; set; } = null!;

      
    }
}