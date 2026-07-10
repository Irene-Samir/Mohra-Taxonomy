namespace El_3ear.Dtos
{
    public class ChatHistoryDtos
    {
        public class SendMessageDto
        {
            public string Question { get; set; } = null!;
        }

        public class ChatHistoryDto
        {
            public int Id { get; set; }

            public string Question { get; set; } = null!;

            public string Answer { get; set; } = null!;

            public DateTime CreatedAt { get; set; }
        }
    }
}