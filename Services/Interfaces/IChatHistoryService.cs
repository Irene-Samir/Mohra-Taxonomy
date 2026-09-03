using El_3ear.Dtos;

namespace El_3ear.Services.Interfaces
{
    public interface IChatHistoryService
    {
        Task<ChatHistoryDtos.ChatHistoryDto> SendMessageAsync(
           int chatSessionId,
            ChatHistoryDtos.SendMessageDto dto);

        Task<List<ChatHistoryDtos.ChatHistoryDto>> GetChatHistoryAsync(
 int chatSessionId);

        Task<bool> DeleteMessageAsync(int messageId);

        Task<bool> ClearChatAsync(int chatSessionId);
    }
}