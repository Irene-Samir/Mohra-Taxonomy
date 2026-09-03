namespace El_3ear.Dtos
{
    public class ChatSessionDtos
    {
        public class CreateChatSessionDto
        {
            public string? Title { get; set; }
        }

        public class ChatSessionDto
        {
            public int Id { get; set; }

            public string Title { get; set; } = null!;

            public DateTime CreatedAt { get; set; }
        }
    }
}