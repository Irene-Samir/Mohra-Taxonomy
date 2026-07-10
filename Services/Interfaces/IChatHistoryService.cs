using El_3ear.Dtos;

namespace El_3ear.Services.Interfaces
{
    public interface IChatHistoryService
    {
        Task<ChatHistoryDtos.ChatHistoryDto> SendMessageAsync(string userId, ChatHistoryDtos.SendMessageDto dto);

        Task<List<ChatHistoryDtos.ChatHistoryDto>> GetUserHistoryAsync(string userId);

        Task<bool> DeleteChatAsync(string userId, int chatId);

        Task<bool> ClearHistoryAsync(string userId);
    }
}